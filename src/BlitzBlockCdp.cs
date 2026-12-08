using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web.Script.Serialization;
using Microsoft.Win32.SafeHandles;

internal sealed class BlitzBlockCdp : IDisposable
{
    private const string Rail = "[class~=\"\uD83E\uDD11-wrapper\"]";
    private const string BridgeName = "__blitzBlockBridge";

    private readonly SafeFileHandle writePipe;
    private readonly SafeFileHandle readPipe;
    private readonly FileStream writer;
    private readonly FileStream reader;
    private readonly object writeLock = new object();
    private readonly object pendingLock = new object();
    private readonly object stateLock = new object();
    private readonly Dictionary<int, Action<Dictionary<string, object>>> pending = new Dictionary<int, Action<Dictionary<string, object>>>();
    private readonly HashSet<string> pageSessions = new HashSet<string>();
    private readonly Dictionary<string, string> sessionScriptIds = new Dictionary<string, string>();
    private readonly JavaScriptSerializer writeJson = NewSerializer();
    private readonly string traceFile;
    private readonly string version;
    private readonly string root;
    private readonly Thread readThread;
    private readonly FileSystemWatcher customCssWatcher;
    private readonly BlitzBlockLeague league;
    private BlitzBlockFilters filters;
    private BlitzBlockSettings settings;
    private string customCss;
    private string installScript;
    private int sequence;
    private int blockedCount;
    private int syncPending;
    private volatile bool disposed;
    private readonly Dictionary<string, object> update = new Dictionary<string, object>();
    private Version updateVersion;
    private string updateUrl, updateDigest;

    internal Process Process { get; private set; }
    // Verified installer to run once Blitz has closed, set by the dashboard's Update now button.
    internal string PendingUpdate { get; private set; }
    internal int BlockedCount { get { return Interlocked.CompareExchange(ref blockedCount, 0, 0); } }

    private BlitzBlockCdp(Process process, SafeFileHandle writePipe, SafeFileHandle readPipe,
        string version, BlitzBlockFilters filters, string root, BlitzBlockSettings settings)
    {
        Process = process;
        this.writePipe = writePipe;
        this.readPipe = readPipe;
        this.version = version;
        this.filters = filters;
        this.root = root;
        this.settings = settings ?? new BlitzBlockSettings();
        customCss = BlitzBlockSettings.LoadCustomCss(root);
        traceFile = Environment.GetEnvironmentVariable("BLITZ_TEST_TRACE");
        installScript = BuildCurrentBootstrapLocked();
        writer = new FileStream(writePipe, FileAccess.Write, 4096, false);
        reader = new FileStream(readPipe, FileAccess.Read, 4096, false);
        readThread = new Thread(ReadLoop) { IsBackground = true, Name = "BlitzBlockCdp" };
        readThread.Start();

        customCssWatcher = StartCustomCssWatcher(root);
        league = new BlitzBlockLeague(GetSettingsSnapshot, ScheduleStatsSync);

        var attach = new Dictionary<string, object>();
        attach["autoAttach"] = true;
        attach["waitForDebuggerOnStart"] = false;
        attach["flatten"] = true;
        Send("Target.setAutoAttach", attach, null, null);
    }

    internal static BlitzBlockCdp Start(string blitzExe, string version, bool autostart,
        BlitzBlockFilters filters, string root, BlitzBlockSettings settings)
    {
        if (filters == null) filters = BlitzBlockFilters.LoadBundled();
        if (settings == null) settings = BlitzBlockSettings.Load(root);
        string commandLine = BuildCommandLine(blitzExe, filters.Domains, autostart);
        SafeFileHandle childRead, parentWrite, parentRead, childWrite;
        CreateInheritablePipe(out childRead, out parentWrite, true);
        try
        {
            CreateInheritablePipe(out parentRead, out childWrite, false);
            try
            {
                Process process = SpawnWithPipeFds(blitzExe, commandLine, childRead, childWrite);
                childRead.Dispose();
                childWrite.Dispose();
                return new BlitzBlockCdp(process, parentWrite, parentRead, version, filters, root, settings);
            }
            catch
            {
                if (parentRead != null) parentRead.Dispose();
                if (childWrite != null) childWrite.Dispose();
                throw;
            }
        }
        catch
        {
            childRead.Dispose();
            parentWrite.Dispose();
            throw;
        }
    }

    private FileSystemWatcher StartCustomCssWatcher(string folder)
    {
        if (String.IsNullOrEmpty(folder) || !Directory.Exists(folder)) return null;
        try
        {
            var watcher = new FileSystemWatcher(folder, BlitzBlockSettings.CustomCssFileName);
            watcher.NotifyFilter = NotifyFilters.LastWrite | NotifyFilters.Size | NotifyFilters.FileName;
            FileSystemEventHandler onChange = delegate
            {
                ThreadPool.QueueUserWorkItem(delegate
                {
                    Thread.Sleep(150);
                    ReloadCustomCss();
                });
            };
            watcher.Changed += onChange;
            watcher.Created += onChange;
            watcher.Deleted += onChange;
            watcher.Renamed += delegate { onChange(null, null); };
            watcher.EnableRaisingEvents = true;
            return watcher;
        }
        catch (IOException) { return null; }
        catch (UnauthorizedAccessException) { return null; }
    }

    private BlitzBlockSettings GetSettingsSnapshot()
    {
        lock (stateLock)
        {
            return settings.Clone();
        }
    }

    private string BuildCurrentStateJsonLocked()
    {
        return BlitzBlockUi.BuildStateJson(
            version,
            filters == null ? 1 : filters.Version,
            BlockedCount,
            settings,
            filters == null ? "" : filters.Css,
            customCss,
            league == null ? null : league.Snapshot(),
            new Dictionary<string, object>(update));
    }

    private string BuildCurrentBootstrapLocked()
    {
        return BlitzBlockUi.BuildBootstrapScript(BuildCurrentStateJsonLocked());
    }

    internal void UpdateFilters(BlitzBlockFilters updated)
    {
        if (updated == null || disposed) return;
        lock (stateLock)
        {
            if (updated.Version <= filters.Version) return;
            filters = updated;
        }
        ApplyNetworkBlockAll();
        BroadcastState(true);
    }

    private void ReloadCustomCss()
    {
        if (disposed) return;
        string latest = BlitzBlockSettings.LoadCustomCss(root);
        lock (stateLock)
        {
            if (latest == customCss) return;
            customCss = latest;
        }
        BroadcastState(true);
    }

    private void ApplyNetworkBlockAll()
    {
        string[] sessions;
        string[] patterns;
        lock (stateLock)
        {
            sessions = new string[pageSessions.Count];
            pageSessions.CopyTo(sessions);
            patterns = settings.Paused ? new string[0] : filters.AllBlockedUrlPatterns();
        }
        foreach (string sessionId in sessions) SendBlockedUrls(sessionId, patterns);
    }

    private void ScheduleStatsSync()
    {
        if (disposed || Interlocked.CompareExchange(ref syncPending, 1, 0) != 0) return;
        ThreadPool.QueueUserWorkItem(delegate
        {
            Thread.Sleep(300);
            Interlocked.Exchange(ref syncPending, 0);
            BroadcastState(false);
        });
    }

    private void BroadcastState(bool updateNewDocument)
    {
        if (disposed) return;
        string stateJson, script;
        string[] sessions;
        lock (stateLock)
        {
            stateJson = BuildCurrentStateJsonLocked();
            if (updateNewDocument) installScript = BlitzBlockUi.BuildBootstrapScript(stateJson);
            script = installScript;
            sessions = new string[pageSessions.Count];
            pageSessions.CopyTo(sessions);
        }

        string syncJs = "window.__blitzBlockSync && window.__blitzBlockSync(" + stateJson + ");";
        foreach (string sessionId in sessions)
        {
            if (updateNewDocument)
                RegisterNewDocumentScript(sessionId, script);
            var evalParams = new Dictionary<string, object>();
            evalParams["expression"] = syncJs;
            Send("Runtime.evaluate", evalParams, sessionId, null);
        }
    }

    private void RegisterNewDocumentScript(string sessionId, string script)
    {
        string previousId;
        lock (stateLock)
        {
            if (sessionScriptIds.TryGetValue(sessionId, out previousId))
                sessionScriptIds.Remove(sessionId);
        }
        if (!String.IsNullOrEmpty(previousId))
        {
            var removeParams = new Dictionary<string, object>();
            removeParams["identifier"] = previousId;
            Send("Page.removeScriptToEvaluateOnNewDocument", removeParams, sessionId, null);
        }
        var addScript = new Dictionary<string, object>();
        addScript["source"] = script;
        Send("Page.addScriptToEvaluateOnNewDocument", addScript, sessionId, delegate(Dictionary<string, object> response)
        {
            var result = GetMap(response, "result");
            string id = GetString(result, "identifier");
            if (String.IsNullOrEmpty(id)) return;
            string stale = null;
            lock (stateLock)
            {
                if (!pageSessions.Contains(sessionId)) return;
                sessionScriptIds.TryGetValue(sessionId, out stale);
                sessionScriptIds[sessionId] = id;
            }
            if (!String.IsNullOrEmpty(stale) && stale != id)
            {
                var removeParams = new Dictionary<string, object>();
                removeParams["identifier"] = stale;
                Send("Page.removeScriptToEvaluateOnNewDocument", removeParams, sessionId, null);
            }
        });
    }

    private void HandleBridgeAction(string rawPayload)
    {
        if (String.IsNullOrEmpty(rawPayload) || disposed) return;
        Dictionary<string, object> msg;
        try { msg = NewSerializer().DeserializeObject(rawPayload) as Dictionary<string, object>; }
        catch (ArgumentException) { return; }
        if (msg == null) return;

        string action = GetString(msg, "action");
        string value = GetString(msg, "value") ?? "";

        // Ad-blocking only: extras actions are ignored even if a stale page sends them.
        bool adOnlyNow;
        lock (stateLock) adOnlyNow = settings.AdOnly;
        if (adOnlyNow && (action == "saveEncounters" || action == "loadEncounters" || action == "loadAllEncounters"
            || action == "openEncountersFile" || action == "saveInsights" || action == "loadInsights"
            || action == "loadAllInsights" || action == "openInsightsFile" || action == "openExternalUrl"
            || action == "openCustomCss" || action == "reloadCustomCss" || action == "setMuted" || action == "setTheme"
            || action == "setDefaultSite" || action == "setLcuAutoFocus" || action == "setLcuMinimizeInGame"
            || action == "setLcuAutoAccept" || action == "setLiveHudEnabled" || action == "setLiveAutoPostGame"
            || action == "setLcuAutoMuteInGame" || action == "setLcuAutoHover" || action == "setLcuHoverChamps"
            || action == "setLcuAutoRequeue" || action == "cancelAutoRequeue" || action == "setCustomAccent"
            || action == "setAutoRegionTheme" || action == "setRegionThemeWinsAccent"
            || action == "getChampRoster" || action == "saveSeasonCardPng")) return;

        if (action == "setTheme")
        {
            string normalized = BlitzBlockSettings.NormalizeTheme(value);
            lock (stateLock)
            {
                settings.Theme = normalized;
                settings.Save(root);
            }
            BroadcastState(true);
        }
        else if (action == "setPaused")
        {
            bool paused = String.Equals(value, "true", StringComparison.OrdinalIgnoreCase);
            lock (stateLock)
            {
                settings.Paused = paused;
                settings.Save(root);
            }
            ApplyNetworkBlockAll();
            BroadcastState(true);
        }
        else if (action == "setAdOnly")
        {
            bool on = String.Equals(value, "true", StringComparison.OrdinalIgnoreCase);
            lock (stateLock)
            {
                settings.AdOnly = on;
                settings.Save(root);
            }
            BroadcastState(true);
        }
        else if (action == "setMuted")
        {
            bool muted = String.Equals(value, "true", StringComparison.OrdinalIgnoreCase);
            lock (stateLock)
            {
                settings.Muted = muted;
                settings.Save(root);
            }
            BroadcastState(true);
        }
        else if (action == "reloadCustomCss")
        {
            string latest = BlitzBlockSettings.LoadCustomCss(root);
            lock (stateLock)
            {
                customCss = latest;
            }
            BroadcastState(true);
        }
        else if (action == "openCustomCss")
        {
            try
            {
                string path = BlitzBlockSettings.EnsureCustomCssFile(root);
                if (!String.IsNullOrEmpty(path))
                    Process.Start(new ProcessStartInfo(path) { UseShellExecute = true });
            }
            catch (Exception error) { WriteTrace("openCustomCss failed: " + error.Message); }
        }
        else if (action == "setDefaultSite")
        {
            string site = BlitzBlockSettings.NormalizeSite(value);
            lock (stateLock)
            {
                settings.DefaultSite = site;
                settings.Save(root);
            }
            BroadcastState(true);
        }
        else if (action == "setLcuAutoFocus" || action == "setLcuMinimizeInGame"
            || action == "setLcuAutoAccept" || action == "setLiveHudEnabled" || action == "setLiveAutoPostGame"
            || action == "setLcuAutoMuteInGame" || action == "setLcuAutoHover" || action == "setLcuAutoRequeue"
            || action == "setAutoRegionTheme" || action == "setRegionThemeWinsAccent")
        {
            bool flag = String.Equals(value, "true", StringComparison.OrdinalIgnoreCase);
            lock (stateLock)
            {
                if (action == "setLcuAutoFocus") settings.LcuAutoFocus = flag;
                else if (action == "setLcuMinimizeInGame") settings.LcuMinimizeInGame = flag;
                else if (action == "setLcuAutoAccept") settings.LcuAutoAccept = flag;
                else if (action == "setLiveHudEnabled") settings.LiveHudEnabled = flag;
                else if (action == "setLiveAutoPostGame") settings.LiveAutoPostGame = flag;
                else if (action == "setLcuAutoMuteInGame") settings.LcuAutoMuteInGame = flag;
                else if (action == "setLcuAutoHover") settings.LcuAutoHover = flag;
                else if (action == "setLcuAutoRequeue") settings.LcuAutoRequeue = flag;
                else if (action == "setAutoRegionTheme") settings.AutoRegionTheme = flag;
                else if (action == "setRegionThemeWinsAccent") settings.RegionThemeWinsAccent = flag;
                settings.Save(root);
            }
            BroadcastState(true);
        }
        else if (action == "setLcuHoverChamps")
        {
            try
            {
                var rawMap = NewSerializer().DeserializeObject(value) as Dictionary<string, object>;
                if (rawMap != null)
                {
                    var strMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                    foreach (var kv in rawMap)
                        strMap[kv.Key] = kv.Value == null ? "" : Convert.ToString(kv.Value);
                    var normalized = BlitzBlockSettings.NormalizeHoverChamps(strMap);
                    lock (stateLock)
                    {
                        settings.LcuHoverChamps = normalized;
                        settings.Save(root);
                    }
                    BroadcastState(true);
                }
            }
            catch (Exception error) { WriteTrace("setLcuHoverChamps failed: " + error.Message); }
        }
        else if (action == "cancelAutoRequeue")
        {
            if (league != null) league.CancelAutoRequeue();
            BroadcastState(false);
        }
        else if (action == "setCustomAccent")
        {
            try
            {
                string trimmed = value.Trim();
                int newHue = -2;
                int newSat = -2;
                if (String.Equals(trimmed, "reset", StringComparison.OrdinalIgnoreCase) || trimmed == "-1")
                {
                    newHue = -1;
                    newSat = 100;
                }
                else if (trimmed.StartsWith("{"))
                {
                    var obj = NewSerializer().DeserializeObject(trimmed) as Dictionary<string, object>;
                    if (obj != null)
                    {
                        object hv, sv;
                        if (obj.TryGetValue("hue", out hv) && hv != null)
                            newHue = BlitzBlockSettings.NormalizeHue(Convert.ToInt32(hv));
                        if (obj.TryGetValue("sat", out sv) && sv != null)
                            newSat = BlitzBlockSettings.NormalizeSat(Convert.ToInt32(sv));
                    }
                }
                else
                {
                    int parsedHue;
                    if (Int32.TryParse(trimmed, out parsedHue))
                        newHue = BlitzBlockSettings.NormalizeHue(parsedHue);
                }

                if (newHue != -2 || newSat != -2)
                {
                    lock (stateLock)
                    {
                        if (newHue != -2) settings.CustomAccentHue = newHue;
                        if (newSat != -2) settings.CustomAccentSat = newSat;
                        settings.Save(root);
                    }
                    BroadcastState(true);
                }
            }
            catch (Exception error) { WriteTrace("setCustomAccent failed: " + error.Message); }
        }
        else if (action == "checkUpdate")
        {
            lock (stateLock)
            {
                if (GetString(update, "status") == "checking" || GetString(update, "status") == "updating") return;
                SetUpdateLocked("checking", null, null);
            }
            BroadcastState(false);
            try
            {
                string url, digest;
                Version latest = BlitzBlockUpdate.Check(out url, out digest);
                lock (stateLock)
                {
                    updateVersion = latest;
                    updateUrl = url;
                    updateDigest = digest;
                    if (latest == null) SetUpdateLocked("current", null, null);
                    else SetUpdateLocked("available", latest.ToString(3), null);
                }
            }
            catch (Exception error)
            {
                BlitzBlockUpdate.Log("Update check failed: " + error.Message);
                lock (stateLock) SetUpdateLocked("error", null, "Couldn't reach GitHub");
            }
            BroadcastState(false);
        }
        else if (action == "applyUpdate")
        {
            Version target;
            string url, digest;
            lock (stateLock)
            {
                if (GetString(update, "status") != "available" || updateVersion == null) return;
                target = updateVersion;
                url = updateUrl;
                digest = updateDigest;
                SetUpdateLocked("updating", target.ToString(3), null);
            }
            BroadcastState(false);
            string installer = null;
            try { installer = BlitzBlockUpdate.Download(target, url, digest); }
            catch (Exception error) { BlitzBlockUpdate.Log("Update download failed: " + error.Message); }
            if (installer == null)
            {
                lock (stateLock) SetUpdateLocked("failed", null, "Download didn't finish or pass verification");
                BroadcastState(false);
                return;
            }
            PendingUpdate = installer;
            CloseBlitz();
        }
        else if (action == "openExternalUrl")
        {
            if (BlitzBlockLeague.IsAllowedExternalUrl(value))
            {
                try { Process.Start(new ProcessStartInfo(value) { UseShellExecute = true }); }
                catch (Exception error) { WriteTrace("openExternalUrl failed: " + error.Message); }
            }
        }
        else if (action == "loadEncounters")
        {
            string payloadJson = BlitzBlockHistory.LoadProfileJson(root, value);
            BroadcastEval("window.__blitzBlockEncounters && window.__blitzBlockEncounters(" + payloadJson + ");");
        }
        else if (action == "loadAllEncounters")
        {
            string payloadJson = BlitzBlockHistory.LoadAllJson(root);
            BroadcastEval("window.__blitzBlockAllEncounters && window.__blitzBlockAllEncounters(" + payloadJson + ");");
        }
        else if (action == "saveEncounters")
        {
            try
            {
                var req = NewSerializer().DeserializeObject(value) as Dictionary<string, object>;
                string profileKey = GetString(req, "profileKey");
                var matches = GetMap(req, "matches");
                if (!String.IsNullOrEmpty(profileKey) && matches != null && matches.Count > 0)
                {
                    int total = BlitzBlockHistory.MergeMatches(root, profileKey, matches);
                    string keyJson = NewSerializer().Serialize(BlitzBlockHistory.NormalizeProfileKey(profileKey));
                    BroadcastEval("window.__blitzBlockEncountersSaved && window.__blitzBlockEncountersSaved(" + keyJson + ", " + total + ");");
                }
            }
            catch (Exception error) { WriteTrace("saveEncounters failed: " + error.Message); }
        }
        else if (action == "openEncountersFile")
        {
            try
            {
                string path = BlitzBlockHistory.EnsureFile(root);
                if (!String.IsNullOrEmpty(path))
                    Process.Start(new ProcessStartInfo("explorer.exe", "/select,\"" + path + "\"") { UseShellExecute = true });
            }
            catch (Exception error) { WriteTrace("openEncountersFile failed: " + error.Message); }
        }
        else if (action == "loadInsights")
        {
            string payloadJson = BlitzBlockHistory.LoadProfileJson(root, value, BlitzBlockHistory.InsightsFileName);
            BroadcastEval("window.__blitzBlockInsights && window.__blitzBlockInsights(" + payloadJson + ");");
        }
        else if (action == "loadAllInsights")
        {
            string payloadJson = BlitzBlockHistory.LoadAllJson(root, BlitzBlockHistory.InsightsFileName);
            BroadcastEval("window.__blitzBlockAllInsights && window.__blitzBlockAllInsights(" + payloadJson + ");");
        }
        else if (action == "getChampRoster")
        {
            string rosterJson = league == null ? "[]" : league.GetChampRosterJson();
            BroadcastEval("window.__blitzBlockChampRoster && window.__blitzBlockChampRoster(" + rosterJson + ");");
        }
        else if (action == "saveSeasonCardPng")
        {
            string savedPath = "";
            bool ok = false;
            try
            {
                string pics = Environment.GetFolderPath(Environment.SpecialFolder.MyPictures);
                if (String.IsNullOrEmpty(pics))
                    pics = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Pictures");
                string targetDir = Path.Combine(pics, "BlitzBlock");
                ok = SaveSeasonCardPngBytes(value, targetDir, out savedPath);
            }
            catch (Exception error)
            {
                WriteTrace("saveSeasonCardPng failed: " + error.Message);
            }
            var resp = new Dictionary<string, object>();
            resp["ok"] = ok;
            resp["path"] = ok ? savedPath : "";
            BroadcastEval("window.__blitzBlockPngSaved && window.__blitzBlockPngSaved(" + NewSerializer().Serialize(resp) + ");");
        }
        else if (action == "saveInsights")
        {
            try
            {
                var req = NewSerializer().DeserializeObject(value) as Dictionary<string, object>;
                string profileKey = GetString(req, "profileKey");
                var matches = GetMap(req, "matches");
                if (!String.IsNullOrEmpty(profileKey) && matches != null && matches.Count > 0)
                {
                    int total = BlitzBlockHistory.MergeMatches(root, profileKey, matches, BlitzBlockHistory.InsightsFileName);
                    string keyJson = NewSerializer().Serialize(BlitzBlockHistory.NormalizeProfileKey(profileKey));
                    BroadcastEval("window.__blitzBlockInsightsSaved && window.__blitzBlockInsightsSaved(" + keyJson + ", " + total + ");");
                }
            }
            catch (Exception error) { WriteTrace("saveInsights failed: " + error.Message); }
        }
        else if (action == "openInsightsFile")
        {
            try
            {
                string path = BlitzBlockHistory.EnsureFile(root, BlitzBlockHistory.InsightsFileName);
                if (!String.IsNullOrEmpty(path))
                    Process.Start(new ProcessStartInfo("explorer.exe", "/select,\"" + path + "\"") { UseShellExecute = true });
            }
            catch (Exception error) { WriteTrace("openInsightsFile failed: " + error.Message); }
        }
    }

    internal static bool SaveSeasonCardPngBytes(string dataUrl, string targetDir, out string savedPath)
    {
        savedPath = "";
        if (String.IsNullOrWhiteSpace(dataUrl) || String.IsNullOrWhiteSpace(targetDir)) return false;
        const int maxPngBytes = 4 * 1024 * 1024;
        const int maxB64Chars = 6 * 1024 * 1024;
        string trimmed = dataUrl.Trim();
        if (trimmed.Length > maxB64Chars) return false;

        const string pngPrefix = "data:image/png;base64,";
        string b64;
        if (trimmed.StartsWith(pngPrefix, StringComparison.OrdinalIgnoreCase))
            b64 = trimmed.Substring(pngPrefix.Length);
        else if (trimmed.StartsWith("data:", StringComparison.OrdinalIgnoreCase))
            return false;
        else
            b64 = trimmed;

        if (String.IsNullOrWhiteSpace(b64)) return false;

        byte[] bytes;
        try { bytes = Convert.FromBase64String(b64); }
        catch (FormatException) { return false; }

        if (bytes.Length < 8 || bytes.Length > maxPngBytes) return false;
        if (bytes[0] != 0x89 || bytes[1] != 0x50 || bytes[2] != 0x4E || bytes[3] != 0x47
            || bytes[4] != 0x0D || bytes[5] != 0x0A || bytes[6] != 0x1A || bytes[7] != 0x0A)
            return false;

        Directory.CreateDirectory(targetDir);
        string stamp = DateTime.Now.ToString("yyyyMMdd-HHmmss");
        string fileName = "blitzblock-season-card-" + stamp + ".png";
        string fullPath = Path.Combine(targetDir, fileName);
        int suffix = 1;
        while (File.Exists(fullPath) && suffix < 100)
        {
            fullPath = Path.Combine(targetDir, "blitzblock-season-card-" + stamp + "-" + suffix + ".png");
            suffix++;
        }
        File.WriteAllBytes(fullPath, bytes);
        savedPath = fullPath;
        return true;
    }

    private void BroadcastEval(string expression)
    {
        if (disposed || String.IsNullOrEmpty(expression)) return;
        string[] sessions;
        lock (stateLock)
        {
            sessions = new string[pageSessions.Count];
            pageSessions.CopyTo(sessions);
        }
        foreach (string sessionId in sessions)
        {
            var evalParams = new Dictionary<string, object>();
            evalParams["expression"] = expression;
            Send("Runtime.evaluate", evalParams, sessionId, null);
        }
    }

    private void SetUpdateLocked(string status, string latest, string message)
    {
        update.Clear();
        update["status"] = status;
        if (latest != null) update["version"] = latest;
        if (message != null) update["message"] = message;
    }

    // The launcher waits on the Blitz process, then hands off to PendingUpdate.
    private void CloseBlitz()
    {
        Send("Browser.close", null, null, null);
        try
        {
            if (Process.WaitForExit(5000)) return;
            BlitzBlockTaskbar.RemoveTray(Process.Id);
            Process.Kill();
        }
        catch (InvalidOperationException) {}
        catch (System.ComponentModel.Win32Exception) {}
    }

    internal static string BuildCommandLine(string blitzExe, string[] domains, bool autostart)
    {
        var rules = new List<string>(domains.Length * 2);
        foreach (string domain in domains)
        {
            rules.Add("MAP " + domain + " ~NOTFOUND");
            rules.Add("MAP *." + domain + " ~NOTFOUND");
        }
        string args = "\"" + blitzExe + "\" \"--host-resolver-rules=" + String.Join(", ", rules.ToArray()) + "\" --remote-debugging-pipe";
        if (autostart) args += " --autostart";
        return args;
    }

    private static JavaScriptSerializer NewSerializer()
    {
        return new JavaScriptSerializer { MaxJsonLength = Int32.MaxValue };
    }

    private void SendBlockedUrls(string sessionId, string[] patterns)
    {
        var blockParams = new Dictionary<string, object>();
        blockParams["urls"] = patterns;
        Send("Network.setBlockedURLs", blockParams, sessionId, null);
    }

    private void Send(string method, Dictionary<string, object> parameters, string sessionId, Action<Dictionary<string, object>> callback)
    {
        int id = Interlocked.Increment(ref sequence);
        if (callback != null)
        {
            lock (pendingLock) pending[id] = callback;
        }
        var payload = new Dictionary<string, object>();
        payload["id"] = id;
        payload["method"] = method;
        payload["params"] = parameters ?? new Dictionary<string, object>();
        if (sessionId != null) payload["sessionId"] = sessionId;

        try
        {
            lock (writeLock)
            {
                if (disposed) return;
                byte[] bytes = Encoding.UTF8.GetBytes(writeJson.Serialize(payload));
                writer.Write(bytes, 0, bytes.Length);
                writer.WriteByte(0);
                writer.Flush();
            }
        }
        catch (IOException) {}
        catch (ObjectDisposedException) {}
    }

    private void ReadLoop()
    {
        var json = NewSerializer();
        var frame = new MemoryStream();
        var chunk = new byte[8192];
        try
        {
            while (!disposed)
            {
                int count = reader.Read(chunk, 0, chunk.Length);
                if (count <= 0) break;
                int start = 0;
                for (int i = 0; i < count; i++)
                {
                    if (chunk[i] != 0) continue;
                    if (i > start) frame.Write(chunk, start, i - start);
                    HandleFrame(json, Encoding.UTF8.GetString(frame.GetBuffer(), 0, (int)frame.Length));
                    frame.SetLength(0);
                    start = i + 1;
                }
                if (start < count) frame.Write(chunk, start, count - start);
            }
        }
        catch (IOException) {}
        catch (ObjectDisposedException) {}
    }

    private void HandleFrame(JavaScriptSerializer json, string raw)
    {
        if (String.IsNullOrEmpty(raw)) return;
        Dictionary<string, object> message;
        try { message = json.DeserializeObject(raw) as Dictionary<string, object>; }
        catch (ArgumentException) { return; }
        if (message == null) return;

        object idObj;
        if (message.TryGetValue("id", out idObj) && idObj is int)
        {
            Action<Dictionary<string, object>> callback = null;
            lock (pendingLock)
            {
                int id = (int)idObj;
                if (pending.TryGetValue(id, out callback)) pending.Remove(id);
            }
            if (callback != null)
            {
                try { callback(message); }
                catch (Exception error) { WriteTrace(error.Message); }
            }
            return;
        }

        object methodObj;
        if (!message.TryGetValue("method", out methodObj)) return;
        string method = methodObj as string;
        var parameters = GetMap(message, "params");
        string sessionId = GetString(message, "sessionId");

        if (method == "Target.attachedToTarget" && parameters != null)
        {
            var info = GetMap(parameters, "targetInfo");
            string attachedSession = GetString(parameters, "sessionId");
            if (info != null && GetString(info, "type") == "page" && !String.IsNullOrEmpty(attachedSession))
                ApplyToPage(attachedSession);
        }
        else if (method == "Target.detachedFromTarget" && parameters != null)
        {
            string detached = GetString(parameters, "sessionId");
            if (!String.IsNullOrEmpty(detached))
            {
                lock (stateLock)
                {
                    pageSessions.Remove(detached);
                    sessionScriptIds.Remove(detached);
                }
            }
        }
        else if (method == "Network.loadingFailed" && parameters != null)
        {
            if (GetString(parameters, "blockedReason") == "inspector")
            {
                Interlocked.Increment(ref blockedCount);
                ScheduleStatsSync();
            }
        }
        else if (method == "Runtime.bindingCalled" && parameters != null)
        {
            if (GetString(parameters, "name") == BridgeName)
            {
                string payload = GetString(parameters, "payload");
                ThreadPool.QueueUserWorkItem(delegate { HandleBridgeAction(payload); });
            }
        }
        else if (method == "Runtime.executionContextCreated" && parameters != null && !String.IsNullOrEmpty(sessionId))
        {
            var context = GetMap(parameters, "context");
            var aux = GetMap(context, "auxData");
            if (context != null && aux != null && aux.ContainsKey("isDefault") && true.Equals(aux["isDefault"]))
            {
                object contextId;
                if (context.TryGetValue("id", out contextId))
                {
                    string script;
                    lock (stateLock) script = installScript;
                    var evalParams = new Dictionary<string, object>();
                    evalParams["expression"] = script;
                    evalParams["contextId"] = contextId;
                    Send("Runtime.evaluate", evalParams, sessionId, null);
                }
            }
        }
    }

    private void ApplyToPage(string sessionId)
    {
        string script;
        string[] blockedUrls;
        lock (stateLock)
        {
            pageSessions.Add(sessionId);
            script = installScript;
            blockedUrls = settings.Paused ? new string[0] : filters.AllBlockedUrlPatterns();
        }
        Send("Network.enable", null, sessionId, null);
        SendBlockedUrls(sessionId, blockedUrls);
        Send("Runtime.enable", null, sessionId, null);
        var binding = new Dictionary<string, object>();
        binding["name"] = BridgeName;
        Send("Runtime.addBinding", binding, sessionId, null);
        RegisterNewDocumentScript(sessionId, script);

        if (!String.IsNullOrEmpty(traceFile))
            ScheduleTraceCheck(sessionId);
    }

    private void ScheduleTraceCheck(string sessionId)
    {
        ThreadPool.QueueUserWorkItem(delegate
        {
            Thread.Sleep(6500);
            if (disposed) return;
            try
            {
                var serializer = NewSerializer();
                string railJs = serializer.Serialize(Rail);
                var state = EvaluateSync(sessionId,
                    "({ host: location.hostname, rail: document.querySelector(" + railJs + ") && getComputedStyle(document.querySelector(" + railJs + ")).display, " +
                    "styles: [...document.querySelectorAll('style')].filter(s => s.textContent.includes('.ads-rail-marker')).length })") as Dictionary<string, object>;
                WriteTrace(state);
                if (state == null || GetString(state, "host") != "blitzapp.gg") return;
                if (!1.Equals(state["styles"]) || GetString(state, "rail") != "none")
                {
                    WriteTrace("Filter state assertion failed");
                    return;
                }
                string headerLabel = EvaluateSync(sessionId,
                    "getComputedStyle(document.querySelector('.blitz-logo > a.blitz-home-link'), '::before').content") as string;
                if (headerLabel != "\"BlitzBlock\"") { WriteTrace("Unexpected header: " + headerLabel); return; }
                WriteTrace("BlitzBlock header verified");
                string pillText = EvaluateSync(sessionId, "document.getElementById('bb-ver-pill')?.textContent?.trim()") as string;
                if (!String.IsNullOrEmpty(pillText) && pillText.Contains("BB v" + version))
                    WriteTrace("Both version labels verified");
                Send("Page.reload", null, sessionId, null);
                for (int i = 0; i < 24 && !disposed; i++)
                {
                    Thread.Sleep(500);
                    object reloaded = EvaluateSync(sessionId,
                        "Boolean(document.querySelector('#blitz-local-promo-filter')?.isConnected && document.querySelector(" + railJs + ") && getComputedStyle(document.querySelector(" + railJs + ")).display === 'none')");
                    if (true.Equals(reloaded)) { WriteTrace("Reload passed"); return; }
                }
                WriteTrace("Reload did not restore filter");
            }
            catch (Exception error) { WriteTrace(error.Message); }
        });
    }

    private object EvaluateSync(string sessionId, string expression)
    {
        var done = new ManualResetEventSlim(false);
        object result = null;
        var evalParams = new Dictionary<string, object>();
        evalParams["expression"] = expression;
        evalParams["returnByValue"] = true;
        Send("Runtime.evaluate", evalParams, sessionId, delegate(Dictionary<string, object> response)
        {
            var outer = GetMap(response, "result");
            var inner = GetMap(outer, "result");
            if (inner != null) inner.TryGetValue("value", out result);
            done.Set();
        });
        done.Wait(5000);
        done.Dispose();
        return result;
    }

    private void WriteTrace(object value)
    {
        if (String.IsNullOrEmpty(traceFile)) return;
        try { File.AppendAllText(traceFile, NewSerializer().Serialize(value) + "\n"); }
        catch (IOException) {}
    }

    private static Dictionary<string, object> GetMap(Dictionary<string, object> map, string key)
    {
        object value;
        return map != null && map.TryGetValue(key, out value) ? value as Dictionary<string, object> : null;
    }

    private static string GetString(Dictionary<string, object> map, string key)
    {
        object value;
        return map != null && map.TryGetValue(key, out value) ? value as string : null;
    }

    public void Dispose()
    {
        lock (writeLock)
        {
            if (disposed) return;
            disposed = true;
        }
        if (league != null) { try { league.Dispose(); } catch {} }
        if (customCssWatcher != null) { try { customCssWatcher.Dispose(); } catch {} }
        try { writer.Dispose(); } catch {}
        try { reader.Dispose(); } catch {}
        try { writePipe.Dispose(); } catch {}
        try { readPipe.Dispose(); } catch {}
        if (Process != null) { try { Process.Dispose(); } catch {} }
    }

    // Build the Microsoft CRT STARTUPINFO.lpReserved2 buffer so Chromium sees fd 3 (read) and fd 4 (write).
    internal static byte[] BuildCrtFdBuffer(IntPtr fd3Read, IntPtr fd4Write)
    {
        const int count = 5;
        const byte fopenPipe = 0x01 | 0x08; // FOPEN | FPIPE
        int handleSize = IntPtr.Size;
        var buffer = new byte[4 + count + count * handleSize];
        BitConverter.GetBytes(count).CopyTo(buffer, 0);
        buffer[4 + 3] = fopenPipe;
        buffer[4 + 4] = fopenPipe;

        long invalid = -1L;
        for (int i = 0; i < count; i++)
        {
            long handle = i == 3 ? fd3Read.ToInt64() : (i == 4 ? fd4Write.ToInt64() : invalid);
            byte[] raw = handleSize == 8 ? BitConverter.GetBytes(handle) : BitConverter.GetBytes((int)handle);
            Buffer.BlockCopy(raw, 0, buffer, 4 + count + i * handleSize, handleSize);
        }
        return buffer;
    }

    private static void CreateInheritablePipe(out SafeFileHandle readEnd, out SafeFileHandle writeEnd, bool inheritRead)
    {
        var security = new SecurityAttributes { Length = Marshal.SizeOf(typeof(SecurityAttributes)), InheritHandle = true };
        if (!CreatePipe(out readEnd, out writeEnd, ref security, 0))
            throw new IOException("CreatePipe failed: " + Marshal.GetLastWin32Error());
        SafeFileHandle parentEnd = inheritRead ? writeEnd : readEnd;
        if (!SetHandleInformation(parentEnd, 1, 0)) // Clear HANDLE_FLAG_INHERIT on parent end.
        {
            int err = Marshal.GetLastWin32Error();
            readEnd.Dispose();
            writeEnd.Dispose();
            throw new IOException("SetHandleInformation failed: " + err);
        }
    }

    private static Process SpawnWithPipeFds(string executable, string commandLine, SafeFileHandle fd3Read, SafeFileHandle fd4Write)
    {
        // Clear ELECTRON_RUN_AS_NODE if inherited from an Electron host so Blitz starts as a browser.
        if (!String.IsNullOrEmpty(Environment.GetEnvironmentVariable("ELECTRON_RUN_AS_NODE")))
            Environment.SetEnvironmentVariable("ELECTRON_RUN_AS_NODE", null);

        byte[] reserved = BuildCrtFdBuffer(fd3Read.DangerousGetHandle(), fd4Write.DangerousGetHandle());
        GCHandle pinned = GCHandle.Alloc(reserved, GCHandleType.Pinned);
        try
        {
            var startup = new StartupInfo();
            startup.Size = Marshal.SizeOf(typeof(StartupInfo));
            startup.Reserved2Size = (ushort)reserved.Length;
            startup.Reserved2 = pinned.AddrOfPinnedObject();

            ProcessInformation info;
            if (!CreateProcess(executable, new StringBuilder(commandLine), IntPtr.Zero, IntPtr.Zero,
                true, 0, IntPtr.Zero, Path.GetDirectoryName(executable), ref startup, out info))
                throw new IOException("CreateProcess failed: " + Marshal.GetLastWin32Error());

            CloseHandle(info.Thread);
            try
            {
                Process process = Process.GetProcessById(info.ProcessId);
                // Opening Handle while ours is still held lets ExitCode work later; without it .NET throws
                // "Process was not started by this object" once Blitz closes.
                IntPtr owned = process.Handle;
                return process;
            }
            finally { CloseHandle(info.Process); }
        }
        finally { pinned.Free(); }
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct SecurityAttributes
    {
        internal int Length;
        internal IntPtr SecurityDescriptor;
        [MarshalAs(UnmanagedType.Bool)] internal bool InheritHandle;
    }

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    private struct StartupInfo
    {
        internal int Size;
        internal string Reserved;
        internal string Desktop;
        internal string Title;
        internal int X, Y, XSize, YSize, XCountChars, YCountChars, FillAttribute, Flags;
        internal short ShowWindow;
        internal ushort Reserved2Size;
        internal IntPtr Reserved2;
        internal IntPtr StdInput, StdOutput, StdError;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct ProcessInformation
    {
        internal IntPtr Process, Thread;
        internal int ProcessId, ThreadId;
    }

    [DllImport("kernel32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool CreatePipe(out SafeFileHandle readPipe, out SafeFileHandle writePipe,
        ref SecurityAttributes security, int size);

    [DllImport("kernel32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool SetHandleInformation(SafeFileHandle handle, uint mask, uint flags);

    [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool CreateProcess(string application, StringBuilder commandLine,
        IntPtr processAttributes, IntPtr threadAttributes,
        [MarshalAs(UnmanagedType.Bool)] bool inheritHandles, uint creationFlags,
        IntPtr environment, string currentDirectory,
        ref StartupInfo startupInfo, out ProcessInformation processInfo);

    [DllImport("kernel32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool CloseHandle(IntPtr handle);
}
