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

    private static readonly Dictionary<string, string> ChampionRegionThemes = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
    private static readonly Dictionary<string, string> ChampionRegionLabels = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

    static BlitzBlockLeague()
    {
        InitChampionRegions(ChampionRegionThemes, ChampionRegionLabels);
    }

    private readonly Func<BlitzBlockSettings> getSettings;
    private readonly Action onChanged;
    private readonly object snapLock = new object();
    private readonly Thread pollThread;
    private volatile bool disposed;

    private bool lcuConnected;
    private string lcuPhase = "Disconnected";
    private string lcuSummoner = "";
    private string lastPhase = "";
    private bool wasLive;
    private bool adOnlyPaused;
    private bool liveActive;
    private string liveMode = "";
    private int liveGameSeconds;
    private int liveCs;
    private double liveCsPerMin;
    private int liveGold;
    private int liveKills;
    private int liveDeaths;
    private int liveAssists;
    private string liveChampion = "";
    private string liveLaneOpp = "";
    private int liveLaneOppCs;
    private int liveLaneCsDiff;
    private bool liveHasLaneOpp;
    private int liveDragonIn = -1;
    private string liveDragonLabel = "";
    private int liveDragonCount;
    private string livePitName = "";
    private int livePitIn = -1;
    private DateTime postGameUntilUtc;
    private bool postGameShown;

    // LCU session & cache state
    private int currentLcuPort;
    private string currentLcuPassword;
    private string currentLcuProtocol = "https";
    private bool lcuSummonerLoaded;
    private bool champRosterLoaded;
    private readonly Dictionary<int, string> champIdToAlias = new Dictionary<int, string>();
    private readonly Dictionary<int, string> champIdToName = new Dictionary<int, string>();
    private readonly Dictionary<string, int> champKeyToId = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
    private string champRosterJson = "[]";

    // Champ Select state
    private string csMyRole = "";
    private string csMyChamp = "";
    private List<Dictionary<string, object>> csEnemies = new List<Dictionary<string, object>>();
    private string lastHoveredActionKey = "";
    private string hoverTryKey = "";
    private int hoverTries;
    // Last champ hovered/locked in Champ Select, kept through loading screen and game until post-game.
    private string gameChamp = "";

    // Post-game debrief & Auto-requeue state
    private Dictionary<string, object> lastLiveSnapshot;
    private Dictionary<string, object> postGameDebrief;
    private int postGameSeq;
    private long lastEogGameId;
    private bool eogFetchedForMatch;
    private int eogFetchAttempts;
    private bool matchDebriefSeqEmitted;
    private bool autoRequeuePending;
    private bool autoRequeuePlayAgainSent;
    private DateTime autoRequeueAtUtc;
    private DateTime autoRequeueGiveUpUtc;
    private bool autoRequeueArmedThisGame;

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
            string activeChamp = ResolveActiveChamp(lcuPhase, liveActive, liveChampion, csMyChamp, gameChamp);

            var map = new Dictionary<string, object>();
            map["lcuConnected"] = lcuConnected;
            map["lcuPhase"] = lcuPhase;
            map["lcuSummoner"] = lcuSummoner;
            map["liveActive"] = liveActive;
            map["liveMode"] = liveMode;
            map["liveGameSeconds"] = liveGameSeconds;
            map["liveCs"] = liveCs;
            map["liveCsPerMin"] = Math.Round(liveCsPerMin, 1);
            map["liveGold"] = liveGold;
            map["liveKills"] = liveKills;
            map["liveDeaths"] = liveDeaths;
            map["liveAssists"] = liveAssists;
            map["liveChampion"] = liveChampion;
            map["liveLaneOpp"] = liveLaneOpp;
            map["liveLaneOppCs"] = liveLaneOppCs;
            map["liveLaneCsDiff"] = liveLaneCsDiff;
            map["liveHasLaneOpp"] = liveHasLaneOpp;
            map["liveDragonIn"] = liveDragonIn;
            map["liveDragonLabel"] = liveDragonLabel;
            map["liveDragonCount"] = liveDragonCount;
            map["livePitName"] = livePitName;
            map["livePitIn"] = livePitIn;
            map["postGameRecent"] = postGameUntilUtc > DateTime.UtcNow;
            map["csMyRole"] = csMyRole;
            map["csMyChamp"] = csMyChamp;
            map["csEnemies"] = csEnemies;
            map["postGameDebrief"] = postGameDebrief;
            map["postGameSeq"] = postGameSeq;
            map["autoRequeueActive"] = autoRequeuePending;
            map["activeChamp"] = activeChamp;
            map["activeRegionTheme"] = ResolveChampionRegionTheme(activeChamp);
            map["activeRegionLabel"] = ResolveChampionRegionLabel(activeChamp);
            return map;
        }
    }

    internal string GetChampRosterJson()
    {
        lock (snapLock)
        {
            return champRosterJson ?? "[]";
        }
    }

    internal void CancelAutoRequeue()
    {
        bool shouldDeleteSearch = false;
        string proto = "https";
        int port = 0;
        string password = null;
        bool stateChanged = false;

        lock (snapLock)
        {
            if (autoRequeuePending)
            {
                autoRequeuePending = false;
                autoRequeuePlayAgainSent = false;
                stateChanged = true;
            }
            if (lcuConnected && lcuPhase == "Matchmaking" && currentLcuPort > 0 && !String.IsNullOrEmpty(currentLcuPassword))
            {
                shouldDeleteSearch = true;
                proto = currentLcuProtocol;
                port = currentLcuPort;
                password = currentLcuPassword;
            }
        }

        if (shouldDeleteSearch)
            LcuRequest("DELETE", proto, port, password, "/lol-lobby/v2/lobby/matchmaking/search");

        if (stateChanged && onChanged != null) onChanged();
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

    internal static Dictionary<string, object> ComputeLiveObjectives(
        double gameTime, string gameMode, object[] events, Dictionary<string, string> playerTeams)
    {
        var result = new Dictionary<string, object>();
        if (!String.Equals(gameMode, "CLASSIC", StringComparison.OrdinalIgnoreCase))
        {
            result["liveDragonIn"] = -1;
            result["liveDragonLabel"] = "";
            result["liveDragonCount"] = 0;
            result["livePitName"] = "";
            result["livePitIn"] = -1;
            return result;
        }

        double now = Math.Max(0.0, gameTime);
        int dragonCount = 0;
        double lastDragonKill = -1.0;
        bool sawElder = false;
        var teamDragons = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

        int hordeCount = 0;
        double lastHordeKill = -1.0;
        bool heraldKilled = false;
        double lastBaronKill = -1.0;

        if (events != null)
        {
            for (int i = 0; i < events.Length; i++)
            {
                var ev = events[i] as Dictionary<string, object>;
                if (ev == null) continue;
                string evName = GetString(ev, "EventName") ?? "";
                double evTime = GetDouble(ev, "EventTime");

                if (evName == "DragonKill")
                {
                    dragonCount++;
                    if (evTime > lastDragonKill) lastDragonKill = evTime;
                    string dType = GetString(ev, "DragonType") ?? "";
                    if (String.Equals(dType, "Elder", StringComparison.OrdinalIgnoreCase))
                        sawElder = true;
                    string killer = GetString(ev, "KillerName") ?? "";
                    if (!String.IsNullOrEmpty(killer) && playerTeams != null)
                    {
                        string team;
                        if (playerTeams.TryGetValue(killer, out team) && !String.IsNullOrEmpty(team))
                        {
                            int prev;
                            teamDragons.TryGetValue(team, out prev);
                            teamDragons[team] = prev + 1;
                        }
                    }
                }
                else if (evName == "HordeKill")
                {
                    hordeCount++;
                    if (evTime > lastHordeKill) lastHordeKill = evTime;
                }
                else if (evName == "HeraldKill")
                {
                    heraldKilled = true;
                }
                else if (evName == "BaronKill")
                {
                    if (evTime > lastBaronKill) lastBaronKill = evTime;
                }
            }
        }

        int maxTeamDragons = 0;
        foreach (var kv in teamDragons)
        {
            if (kv.Value > maxTeamDragons) maxTeamDragons = kv.Value;
        }

        bool elderNext = sawElder || maxTeamDragons >= 4;
        string dragonLabel = elderNext ? "Elder" : "Dragon";
        double dragonAt;
        if (dragonCount == 0)
            dragonAt = 300.0;
        else
            dragonAt = lastDragonKill + (elderNext ? 360.0 : 300.0);
        int dragonIn = (int)Math.Ceiling(Math.Max(0.0, dragonAt - now));

        string pitName;
        int pitIn;
        if (now >= 1200.0 || heraldKilled || lastBaronKill >= 0.0)
        {
            pitName = "Baron";
            double baronAt = lastBaronKill >= 0.0 ? (lastBaronKill + 360.0) : 1200.0;
            pitIn = (int)Math.Ceiling(Math.Max(0.0, baronAt - now));
        }
        else if (now >= 900.0)
        {
            pitName = "Herald";
            pitIn = 0;
        }
        else if (hordeCount >= 6 || (lastHordeKill >= 0.0 && (lastHordeKill + 240.0) >= 885.0))
        {
            pitName = "Herald";
            pitIn = (int)Math.Ceiling(Math.Max(0.0, 900.0 - now));
        }
        else
        {
            pitName = "Grubs";
            double grubsAt = lastHordeKill >= 0.0 ? (lastHordeKill + 240.0) : 360.0;
            pitIn = (int)Math.Ceiling(Math.Max(0.0, grubsAt - now));
        }

        result["liveDragonIn"] = dragonIn;
        result["liveDragonLabel"] = dragonLabel;
        result["liveDragonCount"] = dragonCount;
        result["livePitName"] = pitName;
        result["livePitIn"] = pitIn;
        return result;
    }

    internal static bool IsGamePhase(string phase)
    {
        return phase == "GameStart" || phase == "InProgress" || phase == "Reconnect";
    }

    // Champ Select: live hover/lock. Loading screen, game and Live API blips: the latched Champ Select champ.
    // Post-game, lobby, idle: none, so the user's own theme returns.
    internal static string ResolveActiveChamp(string phase, bool liveActive, string liveChampion, string csMyChamp, string gameChamp)
    {
        if (phase == "ChampSelect") return csMyChamp ?? "";
        if (liveActive && !String.IsNullOrEmpty(ResolveChampionRegionTheme(liveChampion))) return liveChampion;
        if (liveActive || IsGamePhase(phase))
            return !String.IsNullOrEmpty(gameChamp) ? gameChamp : (liveActive ? liveChampion ?? "" : "");
        return "";
    }

    internal static string ResolveChampionRegionTheme(string championAlias)
    {
        string key = NormalizeChampionKey(championAlias);
        if (String.IsNullOrEmpty(key)) return "";
        string theme;
        return ChampionRegionThemes.TryGetValue(key, out theme) ? theme : "";
    }

    internal static string ResolveChampionRegionLabel(string championAlias)
    {
        string key = NormalizeChampionKey(championAlias);
        if (String.IsNullOrEmpty(key)) return "";
        string label;
        return ChampionRegionLabels.TryGetValue(key, out label) ? label : "";
    }

    private static string NormalizeChampionKey(string raw)
    {
        if (String.IsNullOrWhiteSpace(raw)) return "";
        var sb = new StringBuilder(raw.Length);
        for (int i = 0; i < raw.Length; i++)
        {
            char c = raw[i];
            if ((c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z') || (c >= '0' && c <= '9'))
                sb.Append(Char.ToLowerInvariant(c));
        }
        string key = sb.ToString();
        if (key == "monkeyking") return "wukong";
        if (key == "renataglasc") return "renata";
        if (key == "nunuwillump") return "nunu";
        return key;
    }

    private static string NormalizeRole(string raw)
    {
        if (String.IsNullOrWhiteSpace(raw)) return "";
        string s = raw.Trim().ToLowerInvariant();
        if (s == "top") return "TOP";
        if (s == "jungle" || s == "jgl" || s == "jg") return "JGL";
        if (s == "middle" || s == "mid") return "MID";
        if (s == "bottom" || s == "bot" || s == "adc") return "ADC";
        if (s == "utility" || s == "support" || s == "sup" || s == "supp") return "SUP";
        return "";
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
                        changed = lcuConnected || liveActive || lcuPhase != "Disconnected" || postGameShown
                            || !String.IsNullOrEmpty(lcuSummoner) || !String.IsNullOrEmpty(csMyRole)
                            || !String.IsNullOrEmpty(csMyChamp) || csEnemies.Count > 0
                            || postGameDebrief != null || autoRequeuePending;
                        lcuConnected = false;
                        lcuPhase = "Disconnected";
                        lcuSummoner = "";
                        liveActive = false;
                        liveMode = "";
                        liveChampion = "";
                        liveLaneOpp = "";
                        liveLaneOppCs = 0;
                        liveLaneCsDiff = 0;
                        liveHasLaneOpp = false;
                        liveDragonIn = -1;
                        liveDragonLabel = "";
                        liveDragonCount = 0;
                        livePitName = "";
                        livePitIn = -1;
                        postGameUntilUtc = DateTime.MinValue;
                        postGameShown = false;
                        csMyRole = "";
                        csMyChamp = "";
                        gameChamp = "";
                        csEnemies = new List<Dictionary<string, object>>();
                        postGameDebrief = null;
                        autoRequeuePending = false;
                        autoRequeuePlayAgainSent = false;
                        currentLcuPort = 0;
                        currentLcuPassword = null;
                    }
                    wasLive = false;
                    lastHoveredActionKey = "";
                    lastLiveSnapshot = null;
                    lcuSummonerLoaded = false;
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
                        lcuSummonerLoaded = false;
                        champRosterLoaded = false;
                    }
                }

                bool connected = !String.IsNullOrEmpty(phase);
                string displayPhase = connected ? phase : "Disconnected";
                bool resuming = adOnlyPaused;
                adOnlyPaused = false;

                lock (snapLock)
                {
                    currentLcuPort = connected ? port : 0;
                    currentLcuPassword = connected ? password : null;
                    currentLcuProtocol = protocol;
                }

                if (connected)
                {
                    if (!lcuSummonerLoaded && EnsureSummonerLoaded(json, protocol, port, password))
                        changed = true;
                    if (!champRosterLoaded)
                        EnsureChampRosterLoaded(json, protocol, port, password);
                }
                else
                {
                    lock (snapLock)
                    {
                        if (!String.IsNullOrEmpty(lcuSummoner) || !String.IsNullOrEmpty(csMyRole)
                            || !String.IsNullOrEmpty(csMyChamp) || csEnemies.Count > 0 || autoRequeuePending)
                        {
                            lcuSummoner = "";
                            csMyRole = "";
                            csMyChamp = "";
                            csEnemies = new List<Dictionary<string, object>>();
                            autoRequeuePending = false;
                            autoRequeuePlayAgainSent = false;
                            changed = true;
                        }
                    }
                    lastHoveredActionKey = "";
                }

                if (connected && phase != lastPhase)
                {
                    if (phase == "InProgress" || phase == "ChampSelect" || phase == "Lobby")
                    {
                        eogFetchedForMatch = false;
                        eogFetchAttempts = 0;
                        if (phase == "InProgress") matchDebriefSeqEmitted = false;
                    }
                    else if (phase == "EndOfGame" && !eogFetchedForMatch)
                    {
                        eogFetchAttempts = 0;
                    }
                    // After ad-only ends, adopt the current phase without acting (no stale auto-accept).
                    if (!resuming)
                    {
                        if (HandlePhaseTransition(phase, protocol, port, password, cfg))
                            changed = true;
                    }
                    lastPhase = phase;
                }
                else if (!connected)
                {
                    lastPhase = "";
                }

                if (connected && phase == "ChampSelect")
                {
                    if (PollChampSelect(json, protocol, port, password, cfg))
                        changed = true;
                }
                else if (!String.IsNullOrEmpty(lastHoveredActionKey) || HasChampSelectState())
                {
                    lastHoveredActionKey = "";
                    lock (snapLock)
                    {
                        if (!String.IsNullOrEmpty(csMyRole) || !String.IsNullOrEmpty(csMyChamp) || csEnemies.Count > 0)
                        {
                            csMyRole = "";
                            csMyChamp = "";
                            csEnemies = new List<Dictionary<string, object>>();
                            changed = true;
                        }
                    }
                }

                if (connected && (phase == "PreEndOfGame" || phase == "EndOfGame") && !eogFetchedForMatch && eogFetchAttempts < 4)
                {
                    eogFetchAttempts++;
                    if (TryFetchEogStats(json, protocol, port, password))
                        changed = true;
                }

                if (connected)
                {
                    if (TickAutoRequeue(json, phase, protocol, port, password, cfg))
                        changed = true;
                }

                // Poll Riot Live Client Data API (127.0.0.1:2999) when InProgress or game exe is active.
                bool shouldCheckLive = (connected && phase == "InProgress") || IsGameProcessRunning();
                bool nowLive = false;
                if (shouldCheckLive)
                {
                    string liveRaw = LoopbackRequest("GET", "https://127.0.0.1:2999/liveclientdata/allgamedata", 1200, null);
                    if (!String.IsNullOrEmpty(liveRaw))
                    {
                        bool liveChanged;
                        nowLive = UpdateLiveStats(json, liveRaw, out liveChanged);
                        if (liveChanged) changed = true;
                    }
                }

                if (!wasLive && nowLive)
                {
                    matchDebriefSeqEmitted = false;
                    eogFetchedForMatch = false;
                    eogFetchAttempts = 0;
                }

                if (wasLive && !nowLive)
                {
                    lock (snapLock)
                    {
                        liveActive = false;
                        if (cfg != null && cfg.LiveAutoPostGame)
                        {
                            postGameUntilUtc = DateTime.UtcNow.AddSeconds(18);
                            postGameShown = true;
                            BlitzBlockTaskbar.ActivateExistingWindow();
                        }
                        if (!eogFetchedForMatch && lastLiveSnapshot != null)
                        {
                            postGameDebrief = lastLiveSnapshot;
                            if (!matchDebriefSeqEmitted)
                            {
                                postGameSeq++;
                                matchDebriefSeqEmitted = true;
                            }
                        }
                    }
                    changed = true;
                }
                wasLive = nowLive;

                lock (snapLock)
                {
                    // Game over (post-game, lobby, dodge): drop the held champ so the user's theme returns.
                    if (connected && !nowLive && phase != "ChampSelect" && !IsGamePhase(phase)) gameChamp = "";
                    bool postNow = postGameUntilUtc > DateTime.UtcNow;
                    if (lcuConnected != connected || lcuPhase != displayPhase || (!nowLive && liveActive) || postGameShown != postNow)
                    {
                        lcuConnected = connected;
                        lcuPhase = displayPhase;
                        if (!nowLive) liveActive = false;
                        postGameShown = postNow;
                        changed = true;
                    }
                }

                if (changed && onChanged != null) onChanged();
                int sleepMs = (connected && phase == "ChampSelect") ? 500 : ((connected || nowLive) ? 1800 : 4000);
                SleepInterruptible(sleepMs);
            }
            catch (Exception error)
            {
                Trace.WriteLine("BlitzBlockLeague poll error: " + error.Message);
                SleepInterruptible(4000);
            }
        }
    }

    private bool HasChampSelectState()
    {
        lock (snapLock)
        {
            return !String.IsNullOrEmpty(csMyRole) || !String.IsNullOrEmpty(csMyChamp) || csEnemies.Count > 0;
        }
    }

    private bool HandlePhaseTransition(string phase, string protocol, int port, string password, BlitzBlockSettings cfg)
    {
        if (cfg == null) return false;
        bool stateChanged = false;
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

        if (phase == "InProgress" || phase == "ChampSelect")
        {
            autoRequeueArmedThisGame = false;
        }
        // Arm once per game, from either post-game phase (some clients skip EndOfGame or the poll misses it).
        else if ((phase == "PreEndOfGame" || phase == "EndOfGame") && cfg.LcuAutoRequeue && !cfg.AdOnly && !autoRequeueArmedThisGame)
        {
            autoRequeueArmedThisGame = true;
            lock (snapLock)
            {
                autoRequeuePending = true;
                autoRequeuePlayAgainSent = false;
                autoRequeueAtUtc = DateTime.UtcNow.AddSeconds(2.5);
                autoRequeueGiveUpUtc = DateTime.MinValue;
            }
            stateChanged = true;
        }
        return stateChanged;
    }

    private bool TickAutoRequeue(JavaScriptSerializer json, string phase, string protocol, int port, string password, BlitzBlockSettings cfg)
    {
        bool pending;
        bool playAgainSent;
        DateTime atUtc;
        lock (snapLock)
        {
            pending = autoRequeuePending;
            playAgainSent = autoRequeuePlayAgainSent;
            atUtc = autoRequeueAtUtc;
        }
        if (!pending) return false;

        if (cfg == null || !cfg.LcuAutoRequeue || cfg.AdOnly)
        {
            lock (snapLock)
            {
                autoRequeuePending = false;
                autoRequeuePlayAgainSent = false;
            }
            return true;
        }

        // Post-game screens: wait (honor/stats can take any time).
        if (phase == "PreEndOfGame" || phase == "WaitingForStats") return false;

        DateTime now = DateTime.UtcNow;
        if (phase == "EndOfGame" || phase == "Lobby")
        {
            if (now < atUtc) return false;
            DateTime giveUp;
            lock (snapLock)
            {
                if (autoRequeueGiveUpUtc == DateTime.MinValue) autoRequeueGiveUpUtc = now.AddSeconds(20);
                giveUp = autoRequeueGiveUpUtc;
            }
            if (now > giveUp)
            {
                ClearAutoRequeue();
                return true;
            }

            if (phase == "EndOfGame")
            {
                // Retry each poll until the client accepts it; the lobby is often not restorable right away.
                if (!playAgainSent && LcuRequest("POST", protocol, port, password, "/lol-lobby/v2/play-again") != null)
                    lock (snapLock) autoRequeuePlayAgainSent = true;
                return false;
            }

            // Lobby: retry the search each poll until it starts (phase -> Matchmaking ends this) or we give up.
            string lobbyRaw = LcuRequest("GET", protocol, port, password, "/lol-lobby/v2/lobby");
            if (String.IsNullOrEmpty(lobbyRaw)) return false;
            try
            {
                var lobby = json.DeserializeObject(lobbyRaw) as Dictionary<string, object>;
                var localMember = GetMap(lobby, "localMember");
                if (localMember == null) return false;
                if (!GetBool(localMember, "isLeader"))
                {
                    ClearAutoRequeue();
                    return true;
                }
                if (LcuRequest("POST", protocol, port, password, "/lol-lobby/v2/lobby/matchmaking/search") != null)
                {
                    ClearAutoRequeue();
                    return true;
                }
            }
            catch (ArgumentException) {}
            return false;
        }

        // Matchmaking / ChampSelect / anything else: requeue done or overtaken.
        ClearAutoRequeue();
        return true;
    }

    private void ClearAutoRequeue()
    {
        lock (snapLock)
        {
            autoRequeuePending = false;
            autoRequeuePlayAgainSent = false;
        }
    }

    private bool EnsureSummonerLoaded(JavaScriptSerializer json, string protocol, int port, string password)
    {
        string raw = LcuRequest("GET", protocol, port, password, "/lol-summoner/v1/current-summoner");
        if (String.IsNullOrEmpty(raw)) return false;
        try
        {
            var obj = json.DeserializeObject(raw) as Dictionary<string, object>;
            if (obj == null) return false;
            string gameName = GetString(obj, "gameName") ?? "";
            string tagLine = GetString(obj, "tagLine") ?? "";
            string displayName = GetString(obj, "displayName") ?? "";
            string formatted = !String.IsNullOrEmpty(gameName)
                ? (!String.IsNullOrEmpty(tagLine) ? (gameName + "#" + tagLine) : gameName)
                : displayName;
            if (String.IsNullOrEmpty(formatted)) return false;
            lcuSummonerLoaded = true;
            lock (snapLock)
            {
                if (lcuSummoner != formatted)
                {
                    lcuSummoner = formatted;
                    return true;
                }
            }
        }
        catch (ArgumentException) {}
        return false;
    }

    private void EnsureChampRosterLoaded(JavaScriptSerializer json, string protocol, int port, string password)
    {
        string raw = LcuRequest("GET", protocol, port, password, "/lol-game-data/assets/v1/champion-summary.json", null, 2500);
        if (String.IsNullOrEmpty(raw)) return;
        try
        {
            var arr = json.DeserializeObject(raw) as object[];
            if (arr == null || arr.Length == 0) return;

            var idToAlias = new Dictionary<int, string>();
            var idToName = new Dictionary<int, string>();
            var keyToId = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            var roster = new List<Dictionary<string, object>>();

            for (int i = 0; i < arr.Length; i++)
            {
                var item = arr[i] as Dictionary<string, object>;
                if (item == null) continue;
                int id = (int)GetDouble(item, "id");
                if (id <= 0) continue;
                string alias = GetString(item, "alias") ?? "";
                string name = GetString(item, "name") ?? alias;
                if (String.IsNullOrEmpty(alias) && String.IsNullOrEmpty(name)) continue;
                if (String.IsNullOrEmpty(alias)) alias = name;

                idToAlias[id] = alias;
                idToName[id] = name;
                keyToId[alias] = id;
                keyToId[name] = id;
                string normAlias = NormalizeChampionKey(alias);
                if (!String.IsNullOrEmpty(normAlias)) keyToId[normAlias] = id;
                string normName = NormalizeChampionKey(name);
                if (!String.IsNullOrEmpty(normName)) keyToId[normName] = id;

                var entry = new Dictionary<string, object>();
                entry["id"] = id;
                entry["alias"] = alias;
                entry["name"] = name;
                roster.Add(entry);
            }

            if (roster.Count == 0) return;
            roster.Sort(delegate(Dictionary<string, object> a, Dictionary<string, object> b)
            {
                return StringComparer.OrdinalIgnoreCase.Compare(GetString(a, "name") ?? "", GetString(b, "name") ?? "");
            });

            string serialized = json.Serialize(roster);
            lock (snapLock)
            {
                champIdToAlias.Clear();
                foreach (var kv in idToAlias) champIdToAlias[kv.Key] = kv.Value;
                champIdToName.Clear();
                foreach (var kv in idToName) champIdToName[kv.Key] = kv.Value;
                champKeyToId.Clear();
                foreach (var kv in keyToId) champKeyToId[kv.Key] = kv.Value;
                champRosterJson = serialized;
            }
            champRosterLoaded = true;
        }
        catch (ArgumentException) {}
    }

    private string LookupChampAlias(int champId)
    {
        if (champId <= 0) return "";
        lock (snapLock)
        {
            string alias;
            return champIdToAlias.TryGetValue(champId, out alias) ? alias : "";
        }
    }

    private string LookupChampName(int champId)
    {
        if (champId <= 0) return "";
        lock (snapLock)
        {
            string name;
            if (champIdToName.TryGetValue(champId, out name)) return name;
            string alias;
            return champIdToAlias.TryGetValue(champId, out alias) ? alias : "";
        }
    }

    private int ResolveChampId(string nameOrAlias)
    {
        if (String.IsNullOrWhiteSpace(nameOrAlias)) return 0;
        string trimmed = nameOrAlias.Trim();
        string norm = NormalizeChampionKey(trimmed);
        lock (snapLock)
        {
            int id;
            if (champKeyToId.TryGetValue(trimmed, out id)) return id;
            if (!String.IsNullOrEmpty(norm) && champKeyToId.TryGetValue(norm, out id)) return id;
            return 0;
        }
    }

    private bool PollChampSelect(JavaScriptSerializer json, string protocol, int port, string password, BlitzBlockSettings cfg)
    {
        string raw = LcuRequest("GET", protocol, port, password, "/lol-champ-select/v1/session");
        if (String.IsNullOrEmpty(raw)) return false;

        Dictionary<string, object> session;
        try { session = json.DeserializeObject(raw) as Dictionary<string, object>; }
        catch (ArgumentException) { return false; }
        if (session == null) return false;

        long localCellId = (long)GetDouble(session, "localPlayerCellId");
        long gameId = (long)GetDouble(session, "gameId");

        // Index pick actions: locked state per cell + local player's pick action (active hover or completed)
        var lockedCells = new HashSet<long>();
        long localPickActionId = -1;
        int localPickActionChampId = 0;
        bool localPickActionInProgress = false;
        int localCompletedPickChampId = 0;

        object actionsObj;
        session.TryGetValue("actions", out actionsObj);
        var actionGroups = actionsObj as object[];
        if (actionGroups != null)
        {
            for (int g = 0; g < actionGroups.Length; g++)
            {
                var group = actionGroups[g] as object[];
                if (group == null) continue;
                for (int a = 0; a < group.Length; a++)
                {
                    var act = group[a] as Dictionary<string, object>;
                    if (act == null) continue;
                    string type = GetString(act, "type") ?? "";
                    if (!String.Equals(type, "pick", StringComparison.OrdinalIgnoreCase)) continue;
                    long actor = (long)GetDouble(act, "actorCellId");
                    bool completed = GetBool(act, "completed");
                    int champId = (int)GetDouble(act, "championId");
                    if (completed && champId > 0) lockedCells.Add(actor);
                    if (actor == localCellId)
                    {
                        if (completed && champId > 0) localCompletedPickChampId = champId;
                        if (!completed)
                        {
                            bool inProgress = GetBool(act, "isInProgress");
                            if (localPickActionId < 0 || (inProgress && !localPickActionInProgress))
                            {
                                localPickActionId = (long)GetDouble(act, "id");
                                localPickActionChampId = champId;
                                localPickActionInProgress = inProgress;
                            }
                        }
                    }
                }
            }
        }

        string myRole = "";
        int myChampId = 0;
        int myPickIntent = 0;
        object myTeamObj;
        session.TryGetValue("myTeam", out myTeamObj);
        var myTeam = myTeamObj as object[];
        if (myTeam != null)
        {
            for (int i = 0; i < myTeam.Length; i++)
            {
                var m = myTeam[i] as Dictionary<string, object>;
                if (m == null) continue;
                if ((long)GetDouble(m, "cellId") == localCellId)
                {
                    myRole = NormalizeRole(GetString(m, "assignedPosition"));
                    myChampId = (int)GetDouble(m, "championId");
                    myPickIntent = (int)GetDouble(m, "championPickIntent");
                    break;
                }
            }
        }

        // One-shot Auto-Hover (never locks in!)
        if (cfg != null && cfg.LcuAutoHover && !String.IsNullOrEmpty(myRole)
            && cfg.LcuHoverChamps != null && localPickActionId >= 0
            && localPickActionChampId == 0 && myChampId == 0 && myPickIntent == 0)
        {
            string wantedName;
            if (cfg.LcuHoverChamps.TryGetValue(myRole, out wantedName) && !String.IsNullOrEmpty(wantedName))
            {
                int wantedId = ResolveChampId(wantedName);
                string sessionKey = gameId + ":" + localPickActionId;
                if (wantedId > 0 && lastHoveredActionKey != sessionKey)
                {
                    // Only mark done once the LCU accepts it; retry a few polls (session can reject early PATCHes).
                    if (hoverTryKey != sessionKey) { hoverTryKey = sessionKey; hoverTries = 0; }
                    if (hoverTries < 6)
                    {
                        hoverTries++;
                        string body = "{\"championId\":" + wantedId + ",\"completed\":false}";
                        if (LcuRequest("PATCH", protocol, port, password,
                            "/lol-champ-select/v1/session/actions/" + localPickActionId, body) != null)
                        {
                            lastHoveredActionKey = sessionKey;
                            localPickActionChampId = wantedId;
                        }
                    }
                }
            }
        }

        int effectiveMyChampId = ResolveChampSelectChampId(localPickActionChampId, myChampId, localCompletedPickChampId, myPickIntent);
        string myChampAlias = LookupChampAlias(effectiveMyChampId);

        var enemies = new List<Dictionary<string, object>>();
        object theirTeamObj;
        session.TryGetValue("theirTeam", out theirTeamObj);
        var theirTeam = theirTeamObj as object[];
        if (theirTeam != null)
        {
            for (int i = 0; i < theirTeam.Length; i++)
            {
                var e = theirTeam[i] as Dictionary<string, object>;
                if (e == null) continue;
                int eChampId = (int)GetDouble(e, "championId");
                if (eChampId <= 0) continue;
                long eCell = (long)GetDouble(e, "cellId");
                string eAlias = LookupChampAlias(eChampId);
                string eName = LookupChampName(eChampId);
                if (String.IsNullOrEmpty(eAlias) && String.IsNullOrEmpty(eName)) continue;

                var item = new Dictionary<string, object>();
                item["champ"] = !String.IsNullOrEmpty(eAlias) ? eAlias : eName;
                item["name"] = !String.IsNullOrEmpty(eName) ? eName : eAlias;
                item["role"] = NormalizeRole(GetString(e, "assignedPosition"));
                item["locked"] = lockedCells.Contains(eCell);
                enemies.Add(item);
            }
        }

        lock (snapLock)
        {
            bool changed = csMyRole != myRole || csMyChamp != myChampAlias || !EnemiesEqual(csEnemies, enemies);
            if (!String.IsNullOrEmpty(myChampAlias)) gameChamp = myChampAlias;
            if (changed)
            {
                csMyRole = myRole;
                csMyChamp = myChampAlias;
                csEnemies = enemies;
            }
            return changed;
        }
    }

    internal static int ResolveChampSelectChampId(int localPickActionChampId, int myChampId, int localCompletedPickChampId, int myPickIntent)
    {
        if (localPickActionChampId > 0) return localPickActionChampId;
        if (myChampId > 0) return myChampId;
        if (localCompletedPickChampId > 0) return localCompletedPickChampId;
        return myPickIntent > 0 ? myPickIntent : 0;
    }

    private static bool EnemiesEqual(List<Dictionary<string, object>> a, List<Dictionary<string, object>> b)
    {
        if (a == null && b == null) return true;
        if (a == null || b == null || a.Count != b.Count) return false;
        for (int i = 0; i < a.Count; i++)
        {
            if (GetString(a[i], "champ") != GetString(b[i], "champ")
                || GetString(a[i], "role") != GetString(b[i], "role")
                || GetBool(a[i], "locked") != GetBool(b[i], "locked"))
                return false;
        }
        return true;
    }

    private bool TryFetchEogStats(JavaScriptSerializer json, string protocol, int port, string password)
    {
        string raw = LcuRequest("GET", protocol, port, password, "/lol-end-of-game/v1/eog-stats-block", null, 2000);
        if (String.IsNullOrEmpty(raw)) return false;

        Dictionary<string, object> eog;
        try { eog = json.DeserializeObject(raw) as Dictionary<string, object>; }
        catch (ArgumentException) { return false; }
        if (eog == null) return false;

        long gameId = (long)GetDouble(eog, "gameId");
        var localPlayer = GetMap(eog, "localPlayer");
        if (gameId <= 0 || localPlayer == null) return false;

        int duration = (int)Math.Max(0, GetDouble(eog, "gameLength"));
        int myTeamId = (int)GetDouble(localPlayer, "teamId");
        int myChampId = (int)GetDouble(localPlayer, "championId");
        string champ = LookupChampAlias(myChampId);
        if (String.IsNullOrEmpty(champ)) champ = GetString(localPlayer, "championName") ?? "";
        string role = NormalizeRole(GetString(localPlayer, "detectedTeamPosition") ?? GetString(localPlayer, "selectedPosition"));

        var myStats = GetMap(localPlayer, "stats");
        int kills = (int)GetDouble(myStats, "CHAMPIONS_KILLED");
        int deaths = (int)GetDouble(myStats, "NUM_DEATHS");
        int assists = (int)GetDouble(myStats, "ASSISTS");
        int cs = (int)(GetDouble(myStats, "MINIONS_KILLED") + GetDouble(myStats, "NEUTRAL_MINIONS_KILLED"));
        double goldEarned = GetDouble(myStats, "GOLD_EARNED");
        double myDmg = GetDouble(myStats, "TOTAL_DAMAGE_DEALT_TO_CHAMPIONS");
        int visionScore = (int)GetDouble(myStats, "VISION_SCORE");
        bool win = GetDouble(myStats, "WIN") >= 1.0;

        int teamKills = 0;
        double teamDmg = 0.0;
        var participants = new List<Dictionary<string, object>>();

        object teamsObj;
        eog.TryGetValue("teams", out teamsObj);
        var teams = teamsObj as object[];
        if (teams != null)
        {
            for (int t = 0; t < teams.Length; t++)
            {
                var team = teams[t] as Dictionary<string, object>;
                if (team == null) continue;
                int tid = (int)GetDouble(team, "teamId");
                if (tid == myTeamId && GetBool(team, "isWinningTeam")) win = true;

                object playersObj;
                team.TryGetValue("players", out playersObj);
                var players = playersObj as object[];
                if (players == null) continue;
                for (int p = 0; p < players.Length; p++)
                {
                    var pl = players[p] as Dictionary<string, object>;
                    if (pl == null) continue;
                    var pStats = GetMap(pl, "stats");
                    if (tid == myTeamId)
                    {
                        teamKills += (int)GetDouble(pStats, "CHAMPIONS_KILLED");
                        teamDmg += GetDouble(pStats, "TOTAL_DAMAGE_DEALT_TO_CHAMPIONS");
                    }
                    int pChampId = (int)GetDouble(pl, "championId");
                    string pChamp = LookupChampAlias(pChampId);
                    if (String.IsNullOrEmpty(pChamp)) pChamp = GetString(pl, "championName") ?? "";
                    string pName = GetString(pl, "riotIdGameName") ?? GetString(pl, "summonerName") ?? "";
                    string pTag = GetString(pl, "riotIdTagLine") ?? "";

                    var part = new Dictionary<string, object>();
                    part["name"] = pName;
                    part["tag"] = pTag;
                    part["champ"] = pChamp;
                    part["team"] = tid;
                    part["sameTeam"] = (tid == myTeamId);
                    participants.Add(part);
                }
            }
        }

        double csm = duration >= 60 ? Math.Round(cs / (duration / 60.0), 1) : 0.0;
        int gpm = duration >= 60 ? (int)Math.Round(goldEarned / (duration / 60.0)) : 0;
        int dmgShare = teamDmg > 0.0 ? (int)Math.Round(100.0 * myDmg / teamDmg) : 0;
        int kp = teamKills > 0 ? (int)Math.Round(100.0 * (kills + assists) / teamKills) : 0;

        var debrief = new Dictionary<string, object>();
        debrief["gameId"] = gameId;
        debrief["queueId"] = (int)GetDouble(eog, "queueId");
        debrief["gameMode"] = GetString(eog, "gameMode") ?? "";
        debrief["win"] = win;
        debrief["champ"] = champ;
        debrief["role"] = role;
        debrief["duration"] = duration;
        debrief["kills"] = kills;
        debrief["deaths"] = deaths;
        debrief["assists"] = assists;
        debrief["cs"] = cs;
        debrief["csm"] = csm;
        debrief["gpm"] = gpm;
        debrief["dmgShare"] = dmgShare;
        debrief["visionScore"] = visionScore;
        debrief["kp"] = kp;
        debrief["teamKills"] = teamKills;
        debrief["participants"] = participants;

        eogFetchedForMatch = true;
        lock (snapLock)
        {
            if (gameId != lastEogGameId)
            {
                lastEogGameId = gameId;
                postGameDebrief = debrief;
                if (!matchDebriefSeqEmitted)
                {
                    postGameSeq++;
                    matchDebriefSeqEmitted = true;
                }
                return true;
            }
        }
        return false;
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
        string gameMode = GetString(gameData, "gameMode") ?? "";
        int secs = (int)Math.Max(0, gameTime);
        int gold = (int)Math.Max(0, GetDouble(activePlayer, "currentGold"));
        string activeRiotId = GetString(activePlayer, "riotId") ?? GetString(activePlayer, "summonerName") ?? "";
        string activeGameName = GetString(activePlayer, "riotIdGameName") ?? "";

        int cs = 0, kills = 0, deaths = 0, assists = 0;
        string champ = "";
        string myPosition = "";
        string myTeam = "";
        var playerTeams = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        if (allPlayers != null)
        {
            for (int i = 0; i < allPlayers.Length; i++)
            {
                var p = allPlayers[i] as Dictionary<string, object>;
                if (p == null) continue;
                string team = GetString(p, "team") ?? "";
                string pRiotId = GetString(p, "riotId") ?? "";
                string pGameName = GetString(p, "riotIdGameName") ?? "";
                string pSummName = GetString(p, "summonerName") ?? "";
                if (!String.IsNullOrEmpty(team))
                {
                    if (!String.IsNullOrEmpty(pRiotId)) playerTeams[pRiotId] = team;
                    if (!String.IsNullOrEmpty(pGameName)) playerTeams[pGameName] = team;
                    if (!String.IsNullOrEmpty(pSummName)) playerTeams[pSummName] = team;
                }

                string pid = !String.IsNullOrEmpty(pRiotId) ? pRiotId : pSummName;
                bool isMe = (!String.IsNullOrEmpty(activeRiotId) && String.Equals(pid, activeRiotId, StringComparison.OrdinalIgnoreCase))
                    || (!String.IsNullOrEmpty(activeGameName) && String.Equals(pGameName, activeGameName, StringComparison.OrdinalIgnoreCase));
                if (isMe)
                {
                    champ = GetString(p, "championName") ?? "";
                    myPosition = GetString(p, "position") ?? "";
                    myTeam = team;
                    var scores = GetMap(p, "scores");
                    if (scores != null)
                    {
                        cs = (int)GetDouble(scores, "creepScore");
                        kills = (int)GetDouble(scores, "kills");
                        deaths = (int)GetDouble(scores, "deaths");
                        assists = (int)GetDouble(scores, "assists");
                    }
                }
            }
        }

        // Lane opponent CS diff on CLASSIC when position is known
        bool hasLaneOpp = false;
        string laneOpp = "";
        int laneOppCs = 0;
        int laneCsDiff = 0;
        int teamKills = 0;
        var liveParticipants = new List<Dictionary<string, object>>();

        if (allPlayers != null)
        {
            bool isClassic = String.Equals(gameMode, "CLASSIC", StringComparison.OrdinalIgnoreCase);
            for (int i = 0; i < allPlayers.Length; i++)
            {
                var p = allPlayers[i] as Dictionary<string, object>;
                if (p == null) continue;
                string team = GetString(p, "team") ?? "";
                string pos = GetString(p, "position") ?? "";
                var scores = GetMap(p, "scores");
                if (!String.IsNullOrEmpty(myTeam) && String.Equals(team, myTeam, StringComparison.OrdinalIgnoreCase))
                    teamKills += (int)GetDouble(scores, "kills");

                if (isClassic && !hasLaneOpp && !String.IsNullOrEmpty(myPosition) && !String.IsNullOrEmpty(myTeam)
                    && !String.IsNullOrEmpty(team) && !String.Equals(team, myTeam, StringComparison.OrdinalIgnoreCase)
                    && String.Equals(pos, myPosition, StringComparison.OrdinalIgnoreCase))
                {
                    hasLaneOpp = true;
                    laneOpp = GetString(p, "championName") ?? "";
                    laneOppCs = (int)GetDouble(scores, "creepScore");
                    laneCsDiff = cs - laneOppCs;
                }

                string pGameName = GetString(p, "riotIdGameName") ?? "";
                string pTag = GetString(p, "riotIdTagLine") ?? "";
                if (String.IsNullOrEmpty(pGameName))
                {
                    string fullId = GetString(p, "riotId") ?? GetString(p, "summonerName") ?? "";
                    int hash = fullId.IndexOf('#');
                    if (hash > 0)
                    {
                        pGameName = fullId.Substring(0, hash);
                        pTag = fullId.Substring(hash + 1);
                    }
                    else
                    {
                        pGameName = fullId;
                    }
                }
                var part = new Dictionary<string, object>();
                part["name"] = pGameName;
                part["tag"] = pTag;
                part["champ"] = GetString(p, "championName") ?? "";
                part["team"] = String.Equals(team, "ORDER", StringComparison.OrdinalIgnoreCase) ? 100 : 200;
                part["sameTeam"] = !String.IsNullOrEmpty(myTeam) && String.Equals(team, myTeam, StringComparison.OrdinalIgnoreCase);
                liveParticipants.Add(part);
            }
        }

        // Objective timers
        var eventsMap = GetMap(root, "events");
        object eventsArrObj = null;
        if (eventsMap != null) eventsMap.TryGetValue("Events", out eventsArrObj);
        var objStats = ComputeLiveObjectives(gameTime, gameMode, eventsArrObj as object[], playerTeams);
        int dragonIn = (int)objStats["liveDragonIn"];
        string dragonLabel = (string)objStats["liveDragonLabel"];
        int dragonCount = (int)objStats["liveDragonCount"];
        string pitName = (string)objStats["livePitName"];
        int pitIn = (int)objStats["livePitIn"];

        double cspm = secs >= 60 ? (cs / (secs / 60.0)) : 0.0;

        // Keep latest live fallback snapshot for post-game debrief if EOG is unavailable
        // Omit win/gpm/dmgShare/visionScore so UI never renders fabricated losses or bogus 0-value levers.
        var fallback = new Dictionary<string, object>();
        fallback["gameId"] = 0L;
        fallback["gameMode"] = gameMode;
        fallback["fallback"] = true;
        fallback["champ"] = champ;
        fallback["role"] = NormalizeRole(myPosition);
        fallback["duration"] = secs;
        fallback["kills"] = kills;
        fallback["deaths"] = deaths;
        fallback["assists"] = assists;
        fallback["cs"] = cs;
        fallback["csm"] = Math.Round(cspm, 1);
        fallback["kp"] = teamKills > 0 ? (int)Math.Round(100.0 * (kills + assists) / teamKills) : 0;
        fallback["teamKills"] = teamKills;
        fallback["participants"] = liveParticipants;
        lastLiveSnapshot = fallback;

        lock (snapLock)
        {
            if (!liveActive || liveMode != gameMode || liveGameSeconds != secs || liveCs != cs
                || liveGold != gold || liveKills != kills || liveDeaths != deaths || liveAssists != assists
                || liveChampion != champ || liveHasLaneOpp != hasLaneOpp || liveLaneOpp != laneOpp
                || liveLaneOppCs != laneOppCs || liveLaneCsDiff != laneCsDiff
                || liveDragonIn != dragonIn || liveDragonLabel != dragonLabel || liveDragonCount != dragonCount
                || livePitName != pitName || livePitIn != pitIn)
            {
                liveActive = true;
                liveMode = gameMode;
                liveGameSeconds = secs;
                liveCs = cs;
                liveCsPerMin = cspm;
                liveGold = gold;
                liveKills = kills;
                liveDeaths = deaths;
                liveAssists = assists;
                liveChampion = champ;
                liveHasLaneOpp = hasLaneOpp;
                liveLaneOpp = laneOpp;
                liveLaneOppCs = laneOppCs;
                liveLaneCsDiff = laneCsDiff;
                liveDragonIn = dragonIn;
                liveDragonLabel = dragonLabel;
                liveDragonCount = dragonCount;
                livePitName = pitName;
                livePitIn = pitIn;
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

    private static string LcuRequest(string method, string protocol, int port, string password, string path, string jsonBody = null, int timeoutMs = 1500)
    {
        return LoopbackRequest(method, protocol + "://127.0.0.1:" + port + path, timeoutMs, password, jsonBody);
    }

    private static string LoopbackRequest(string method, string url, int timeoutMs, string password, string jsonBody = null)
    {
        try
        {
            var req = (HttpWebRequest)WebRequest.Create(url);
            req.Method = method;
            req.Timeout = timeoutMs;
            req.ReadWriteTimeout = timeoutMs;
            req.Proxy = null;
            req.ServicePoint.Expect100Continue = false; // LCU doesn't answer 100-continue; send body with headers
            req.ServerCertificateValidationCallback = LoopbackCertOk;
            if (!String.IsNullOrEmpty(password))
                req.Headers[HttpRequestHeader.Authorization] = "Basic " + Convert.ToBase64String(Encoding.ASCII.GetBytes("riot:" + password));
            if (jsonBody != null)
            {
                byte[] bodyBytes = Encoding.UTF8.GetBytes(jsonBody);
                req.ContentType = "application/json; charset=utf-8";
                req.ContentLength = bodyBytes.Length;
                using (Stream reqStream = req.GetRequestStream())
                    reqStream.Write(bodyBytes, 0, bodyBytes.Length);
            }
            else if (method == "POST" || method == "PATCH" || method == "PUT")
            {
                req.ContentLength = 0;
            }
            using (var resp = (HttpWebResponse)req.GetResponse())
            using (var stream = resp.GetResponseStream())
            using (var reader = new StreamReader(stream, Encoding.UTF8))
                return reader.ReadToEnd();
        }
        catch (WebException error)
        {
            if (method != "GET") LogLcuFailure(method, url, error);
            return null;
        }
        catch (IOException) { return null; }
    }

    // Failed LCU writes (hover/requeue/accept) go to lcu.log next to the exe so misses are diagnosable.
    private static void LogLcuFailure(string method, string url, WebException error)
    {
        try
        {
            string body = "";
            var resp = error.Response as HttpWebResponse;
            if (resp != null)
            {
                using (var reader = new StreamReader(resp.GetResponseStream(), Encoding.UTF8))
                    body = (int)resp.StatusCode + " " + reader.ReadToEnd();
            }
            else body = error.Status.ToString();
            if (body.Length > 400) body = body.Substring(0, 400);
            string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "lcu.log");
            if (File.Exists(path) && new FileInfo(path).Length > 256 * 1024) File.Delete(path);
            int q = url.IndexOf("://127.0.0.1:", StringComparison.Ordinal);
            string shortUrl = q >= 0 ? url.Substring(url.IndexOf('/', q + 3)) : url;
            File.AppendAllText(path, DateTime.Now.ToString("s") + " " + method + " " + shortUrl + " -> " + body + Environment.NewLine);
        }
        catch (Exception) {}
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

    private static bool GetBool(Dictionary<string, object> map, string key)
    {
        object val;
        if (map == null || !map.TryGetValue(key, out val) || val == null) return false;
        if (val is bool) return (bool)val;
        try { return Convert.ToBoolean(val); }
        catch (Exception) { return false; }
    }

    private static double GetDouble(Dictionary<string, object> map, string key)
    {
        object val;
        if (map == null || !map.TryGetValue(key, out val) || val == null) return 0.0;
        try { return Convert.ToDouble(val); }
        catch (Exception) { return 0.0; }
    }

    private static void AddRegionChamps(
        Dictionary<string, string> themes, Dictionary<string, string> labels,
        string themeId, string regionLabel, params string[] champs)
    {
        for (int i = 0; i < champs.Length; i++)
        {
            themes[champs[i]] = themeId;
            labels[champs[i]] = regionLabel;
        }
    }

    private static void InitChampionRegions(Dictionary<string, string> themes, Dictionary<string, string> labels)
    {
        AddRegionChamps(themes, labels, "dracula", "Ionia",
            "ahri", "akali", "hwei", "irelia", "ivern", "jhin", "karma", "kayn", "kennen", "leesin",
            "lillia", "masteryi", "rakan", "sett", "shen", "syndra", "varus", "wukong", "xayah",
            "yasuo", "yone", "yunara", "zed");
        AddRegionChamps(themes, labels, "emerald", "Shadow Isles",
            "elise", "gwen", "hecarim", "kalista", "karthus", "maokai", "thresh", "vex", "viego", "yorick");
        AddRegionChamps(themes, labels, "oled", "The Void",
            "belveth", "chogath", "kaisa", "kassadin", "khazix", "kogmaw", "malzahar", "reksai", "velkoz");
        AddRegionChamps(themes, labels, "hextech", "Piltover",
            "caitlyn", "camille", "ezreal", "heimerdinger", "jayce", "orianna", "seraphine", "vi");
        AddRegionChamps(themes, labels, "zaun", "Zaun",
            "blitzcrank", "drmundo", "ekko", "janna", "jinx", "renata", "singed", "twitch", "urgot",
            "viktor", "warwick", "zac", "zeri", "ziggs");
        AddRegionChamps(themes, labels, "nord", "Freljord",
            "anivia", "ashe", "aurora", "braum", "gnar", "gragas", "lissandra", "nunu", "olaf",
            "ornn", "sejuani", "trundle", "tryndamere", "udyr", "volibear");
        AddRegionChamps(themes, labels, "crimson", "Noxus",
            "ambessa", "briar", "cassiopeia", "darius", "draven", "katarina", "kled", "leblanc",
            "mel", "mordekaiser", "rell", "riven", "samira", "sion", "swain", "talon", "vladimir");
        AddRegionChamps(themes, labels, "amber", "Targon",
            "aphelios", "diana", "leona", "pantheon", "soraka", "taric", "zoe");
        AddRegionChamps(themes, labels, "mocha", "Demacia",
            "fiora", "galio", "garen", "jarvaniv", "kayle", "locke", "lux", "morgana", "poppy",
            "quinn", "shyvana", "sona", "sylas", "vayne", "xinzhao");
        AddRegionChamps(themes, labels, "shurima", "Shurima",
            "akshan", "amumu", "azir", "ksante", "naafiri", "nasus", "rammus", "renekton", "sivir",
            "taliyah", "xerath");
        AddRegionChamps(themes, labels, "bilgewater", "Bilgewater",
            "gangplank", "graves", "illaoi", "missfortune", "nautilus", "nilah", "pyke", "twistedfate");
        AddRegionChamps(themes, labels, "ixtal", "Ixtal",
            "malphite", "milio", "neeko", "nidalee", "qiyana", "rengar", "skarner", "zyra");
        AddRegionChamps(themes, labels, "bandle", "Bandle City",
            "corki", "lulu", "norra", "rumble", "teemo", "tristana", "veigar", "yuumi");
        AddRegionChamps(themes, labels, "runeterra", "Runeterra",
            "aatrox", "alistar", "annie", "aurelionsol", "bard", "brand", "evelynn", "fiddlesticks",
            "fizz", "jax", "kindred", "lucian", "nami", "nocturne", "ryze", "senna", "shaco",
            "smolder", "tahmkench", "zaahen", "zilean");
    }

    public void Dispose()
    {
        disposed = true;
    }
}
