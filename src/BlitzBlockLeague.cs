using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Management;
using System.Net;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web.Script.Serialization;

internal sealed class BlitzBlockLeague : IDisposable
{
    private static readonly Regex AppPortRegex = new Regex(@"--app-port=(\d+)", RegexOptions.Compiled);
    private static readonly Regex AuthTokenRegex = new Regex(@"--remoting-auth-token=([\w\-]+)", RegexOptions.Compiled);
    private static readonly HashSet<string> AllowedExternalHosts = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
    {
        "op.gg", "www.op.gg", "u.gg", "www.u.gg", "xdx.gg", "www.xdx.gg", "deeplol.gg", "www.deeplol.gg"
    };

    private readonly Func<BlitzBlockSettings> getSettings;
    private readonly Action onChanged;
    private readonly object snapLock = new object();
    private readonly Thread pollThread;
    private volatile bool disposed;

    private bool lcuConnected;
    private string lcuPhase = "Disconnected";
    private string lastPhase = "";
    private bool wasLive;
    private bool adOnlyPaused;
    private bool liveActive;
    private int liveGameSeconds;
    private int liveCs;
    private double liveCsPerMin;
    private int liveGold;
    private int liveKills;
    private int liveDeaths;
    private int liveAssists;
    private string liveChampion = "";
    private long postGameTick;

    internal BlitzBlockLeague(Func<BlitzBlockSettings> getSettings, Action onChanged)
    {
        this.getSettings = getSettings;
        this.onChanged = onChanged;
        pollThread = new Thread(PollLoop) { IsBackground = true, Name = "BlitzBlockLeague" };
        pollThread.Start();
    }

    internal Dictionary<string, object> Snapshot()
    {
        lock (snapLock)
        {
            var map = new Dictionary<string, object>();
            map["lcuConnected"] = lcuConnected;
            map["lcuPhase"] = lcuPhase;
            map["liveActive"] = liveActive;
            map["liveGameSeconds"] = liveGameSeconds;
            map["liveCs"] = liveCs;
            map["liveCsPerMin"] = Math.Round(liveCsPerMin, 1);
            map["liveGold"] = liveGold;
            map["liveKills"] = liveKills;
            map["liveDeaths"] = liveDeaths;
            map["liveAssists"] = liveAssists;
            map["liveChampion"] = liveChampion;
            map["postGameRecent"] = postGameTick > 0 && (Environment.TickCount - postGameTick) < 12000;
            return map;
        }
    }

    internal static bool ParseLockfile(string content, out int port, out string password, out string protocol)
    {
        port = 0;
        password = null;
        protocol = null;
        if (String.IsNullOrWhiteSpace(content)) return false;
        string[] parts = content.Trim().Split(':');
        if (parts.Length < 5) return false;
        if (!Int32.TryParse(parts[2], out port) || port <= 0 || port > 65535) return false;
        password = parts[3];
        protocol = parts[4];
        return !String.IsNullOrEmpty(password) && (protocol == "https" || protocol == "http");
    }

    internal static bool IsAllowedExternalUrl(string url)
    {
        if (String.IsNullOrWhiteSpace(url)) return false;
        Uri uri;
        if (!Uri.TryCreate(url, UriKind.Absolute, out uri)) return false;
        return uri.Scheme == Uri.UriSchemeHttps && AllowedExternalHosts.Contains(uri.Host);
    }

    private void PollLoop()
    {
        var json = new JavaScriptSerializer { MaxJsonLength = Int32.MaxValue };
        int port = 0;
        string password = null;
        string protocol = "https";

        while (!disposed)
        {
            try
            {
                bool changed = false;
                BlitzBlockSettings cfg = getSettings();

                if (cfg != null && cfg.AdOnly)
                {
                    // Ad-blocking only: no LCU/Live Client traffic or window actions; clear shown state.
                    lock (snapLock)
                    {
                        changed = lcuConnected || liveActive || lcuPhase != "Disconnected";
                        lcuConnected = false;
                        lcuPhase = "Disconnected";
                        liveActive = false;
                        postGameTick = 0;
                    }
                    wasLive = false;
                    adOnlyPaused = true;
                    if (changed && onChanged != null) onChanged();
                    SleepInterruptible(4000);
                    continue;
                }

                if (port == 0 || String.IsNullOrEmpty(password))
                    TryFindLcuCredentials(out port, out password, out protocol);

                string phase = null;
                if (port > 0 && !String.IsNullOrEmpty(password))
                {
                    string rawPhase = LcuRequest("GET", protocol, port, password, "/lol-gameflow/v1/gameflow-phase");
                    if (rawPhase != null)
                    {
                        phase = rawPhase.Trim().Trim('"');
                    }
                    else
                    {
                        port = 0;
                        password = null;
                    }
                }

                bool connected = !String.IsNullOrEmpty(phase);
                string displayPhase = connected ? phase : "Disconnected";
                bool resuming = adOnlyPaused;
                adOnlyPaused = false;

                if (connected && phase != lastPhase)
                {
                    // After ad-only ends, adopt the current phase without acting (no stale auto-accept).
                    if (!resuming) HandlePhaseTransition(phase, protocol, port, password, cfg);
                    lastPhase = phase;
                }
                else if (!connected)
                {
                    lastPhase = "";
                }

                // Poll Riot Live Client Data API (127.0.0.1:2999) when InProgress or game exe is active.
                bool shouldCheckLive = (connected && phase == "InProgress") || IsGameProcessRunning();
                bool nowLive = false;
                if (shouldCheckLive)
                {
                    string liveRaw = LocalHttpsGet("https://127.0.0.1:2999/liveclientdata/allgamedata", 1200);
                    if (!String.IsNullOrEmpty(liveRaw))
                        nowLive = UpdateLiveStats(json, liveRaw, out changed);
                }

                if (wasLive && !nowLive)
                {
                    lock (snapLock)
                    {
                        liveActive = false;
                        if (cfg != null && cfg.LiveAutoPostGame)
                        {
                            postGameTick = Environment.TickCount;
                            BlitzBlockTaskbar.ActivateExistingWindow();
                        }
                    }
                    changed = true;
                }
                wasLive = nowLive;

                lock (snapLock)
                {
                    if (lcuConnected != connected || lcuPhase != displayPhase || (!nowLive && liveActive))
                    {
                        lcuConnected = connected;
                        lcuPhase = displayPhase;
                        if (!nowLive) liveActive = false;
                        changed = true;
                    }
                }

                if (changed && onChanged != null) onChanged();
                SleepInterruptible(connected || nowLive ? 1800 : 4000);
            }
            catch (Exception error)
            {
                Trace.WriteLine("BlitzBlockLeague poll error: " + error.Message);
                SleepInterruptible(4000);
            }
        }
    }

    private void HandlePhaseTransition(string phase, string protocol, int port, string password, BlitzBlockSettings cfg)
    {
        if (cfg == null) return;
        if (phase == "ReadyCheck" && cfg.LcuAutoAccept)
        {
            LcuRequest("POST", protocol, port, password, "/lol-matchmaking/v1/ready-check/accept");
        }
        else if ((phase == "ChampSelect" || phase == "PreEndOfGame" || phase == "EndOfGame") && cfg.LcuAutoFocus)
        {
            BlitzBlockTaskbar.ActivateExistingWindow();
        }
        else if (phase == "InProgress" && cfg.LcuMinimizeInGame)
        {
            BlitzBlockTaskbar.MinimizeExistingWindow();
        }
    }

    private bool UpdateLiveStats(JavaScriptSerializer json, string raw, out bool changed)
    {
        changed = false;
        Dictionary<string, object> root;
        try { root = json.DeserializeObject(raw) as Dictionary<string, object>; }
        catch (ArgumentException) { return false; }
        if (root == null) return false;

        var gameData = GetMap(root, "gameData");
        var activePlayer = GetMap(root, "activePlayer");
        object allPlayersObj;
        root.TryGetValue("allPlayers", out allPlayersObj);
        var allPlayers = allPlayersObj as object[];
        if (gameData == null || activePlayer == null) return false;

        double gameTime = GetDouble(gameData, "gameTime");
        int secs = (int)Math.Max(0, gameTime);
        int gold = (int)Math.Max(0, GetDouble(activePlayer, "currentGold"));
        string activeRiotId = GetString(activePlayer, "riotId") ?? GetString(activePlayer, "summonerName") ?? "";

        int cs = 0, kills = 0, deaths = 0, assists = 0;
        string champ = "";
        if (allPlayers != null)
        {
            for (int i = 0; i < allPlayers.Length; i++)
            {
                var p = allPlayers[i] as Dictionary<string, object>;
                if (p == null) continue;
                string pid = GetString(p, "riotId") ?? GetString(p, "summonerName") ?? "";
                if (!String.IsNullOrEmpty(activeRiotId) && String.Equals(pid, activeRiotId, StringComparison.OrdinalIgnoreCase))
                {
                    champ = GetString(p, "championName") ?? "";
                    var scores = GetMap(p, "scores");
                    if (scores != null)
                    {
                        cs = (int)GetDouble(scores, "creepScore");
                        kills = (int)GetDouble(scores, "kills");
                        deaths = (int)GetDouble(scores, "deaths");
                        assists = (int)GetDouble(scores, "assists");
                    }
                    break;
                }
            }
        }

        double cspm = secs >= 60 ? (cs / (secs / 60.0)) : 0.0;
        lock (snapLock)
        {
            if (!liveActive || liveGameSeconds != secs || liveCs != cs || liveGold != gold || liveKills != kills || liveDeaths != deaths || liveAssists != assists || liveChampion != champ)
            {
                liveActive = true;
                liveGameSeconds = secs;
                liveCs = cs;
                liveCsPerMin = cspm;
                liveGold = gold;
                liveKills = kills;
                liveDeaths = deaths;
                liveAssists = assists;
                liveChampion = champ;
                changed = true;
            }
        }
        return true;
    }

    private static bool IsGameProcessRunning()
    {
        Process[] procs = Process.GetProcessesByName("League of Legends");
        bool running = procs.Length > 0;
        for (int i = 0; i < procs.Length; i++) procs[i].Dispose();
        return running;
    }

    private static bool TryFindLcuCredentials(out int port, out string password, out string protocol)
    {
        port = 0;
        password = null;
        protocol = "https";

        try
        {
            using (var search = new ManagementObjectSearcher(
                "SELECT ExecutablePath, CommandLine FROM Win32_Process WHERE Name = 'LeagueClientUx.exe'"))
            using (var results = search.Get())
            {
                foreach (ManagementObject proc in results)
                using (proc)
                {
                    string cmd = proc["CommandLine"] as string;
                    if (!String.IsNullOrEmpty(cmd))
                    {
                        Match pm = AppPortRegex.Match(cmd);
                        Match tm = AuthTokenRegex.Match(cmd);
                        int parsedPort;
                        if (pm.Success && tm.Success && Int32.TryParse(pm.Groups[1].Value, out parsedPort))
                        {
                            port = parsedPort;
                            password = tm.Groups[1].Value;
                            protocol = "https";
                            return true;
                        }
                    }
                    string exe = proc["ExecutablePath"] as string;
                    if (!String.IsNullOrEmpty(exe))
                    {
                        string lockPath = Path.Combine(Path.GetDirectoryName(exe), "lockfile");
                        if (TryReadLockfile(lockPath, out port, out password, out protocol)) return true;
                    }
                }
            }
        }
        catch (Exception) {}

        return TryReadLockfile(@"C:\Riot Games\League of Legends\lockfile", out port, out password, out protocol);
    }

    private static bool TryReadLockfile(string path, out int port, out string password, out string protocol)
    {
        port = 0;
        password = null;
        protocol = "https";
        if (String.IsNullOrEmpty(path) || !File.Exists(path)) return false;
        try
        {
            using (var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            using (var reader = new StreamReader(stream, Encoding.UTF8))
                return ParseLockfile(reader.ReadToEnd(), out port, out password, out protocol);
        }
        catch (IOException) { return false; }
        catch (UnauthorizedAccessException) { return false; }
    }

    private static string LcuRequest(string method, string protocol, int port, string password, string path)
    {
        string url = protocol + "://127.0.0.1:" + port + path;
        try
        {
            var req = (HttpWebRequest)WebRequest.Create(url);
            req.Method = method;
            req.Timeout = 1500;
            req.ReadWriteTimeout = 1500;
            req.Proxy = null;
            req.ServerCertificateValidationCallback = LoopbackCertOk;
            string auth = Convert.ToBase64String(Encoding.ASCII.GetBytes("riot:" + password));
            req.Headers[HttpRequestHeader.Authorization] = "Basic " + auth;
            if (method == "POST") req.ContentLength = 0;
            using (var resp = (HttpWebResponse)req.GetResponse())
            using (var stream = resp.GetResponseStream())
            using (var reader = new StreamReader(stream, Encoding.UTF8))
                return reader.ReadToEnd();
        }
        catch (WebException) { return null; }
        catch (IOException) { return null; }
    }

    private static string LocalHttpsGet(string url, int timeoutMs)
    {
        try
        {
            var req = (HttpWebRequest)WebRequest.Create(url);
            req.Method = "GET";
            req.Timeout = timeoutMs;
            req.ReadWriteTimeout = timeoutMs;
            req.Proxy = null;
            req.ServerCertificateValidationCallback = LoopbackCertOk;
            using (var resp = (HttpWebResponse)req.GetResponse())
            using (var stream = resp.GetResponseStream())
            using (var reader = new StreamReader(stream, Encoding.UTF8))
                return reader.ReadToEnd();
        }
        catch (WebException) { return null; }
        catch (IOException) { return null; }
    }

    private static bool LoopbackCertOk(object sender, X509Certificate cert, X509Chain chain, SslPolicyErrors errors)
    {
        var req = sender as HttpWebRequest;
        return req != null && req.RequestUri != null && req.RequestUri.IsLoopback;
    }

    private void SleepInterruptible(int totalMs)
    {
        int slept = 0;
        while (!disposed && slept < totalMs)
        {
            int step = Math.Min(250, totalMs - slept);
            Thread.Sleep(step);
            slept += step;
        }
    }

    private static Dictionary<string, object> GetMap(Dictionary<string, object> map, string key)
    {
        object val;
        return map != null && map.TryGetValue(key, out val) ? val as Dictionary<string, object> : null;
    }

    private static string GetString(Dictionary<string, object> map, string key)
    {
        object val;
        return map != null && map.TryGetValue(key, out val) ? val as string : null;
    }

    private static double GetDouble(Dictionary<string, object> map, string key)
    {
        object val;
        if (map == null || !map.TryGetValue(key, out val) || val == null) return 0.0;
        try { return Convert.ToDouble(val); }
        catch (Exception) { return 0.0; }
    }

    public void Dispose()
    {
        disposed = true;
    }
}
