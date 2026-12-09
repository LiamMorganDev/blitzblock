using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Web.Script.Serialization;

internal sealed class BlitzBlockSettings
{
    internal const string FileName = "settings.json";
    internal const string CustomCssFileName = "custom.css";
    internal const string DefaultTheme = "blitzblock";
    internal const string DefaultExternalSite = "opgg";
    // 1 = recommended defaults applied once; 2 = auto-requeue forced off once. Each step runs once per file.
    internal const int CurrentDefaultsVersion = 2;

    private static readonly HashSet<string> ValidThemes = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
    {
        "blitz", "blitzblock", "dracula", "emerald", "oled",
        "hextech", "zaun", "nord", "crimson", "amber",
        "mocha", "shurima", "bilgewater", "ixtal", "bandle", "runeterra"
    };

    private static readonly HashSet<string> ValidSites = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
    {
        "opgg", "ugg", "lolalytics", "deeplol"
    };

    private static readonly Dictionary<string, string> RoleAliases = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
    {
        { "TOP", "TOP" },
        { "JGL", "JGL" }, { "JG", "JGL" }, { "JUNGLE", "JGL" },
        { "MID", "MID" }, { "MIDDLE", "MID" },
        { "ADC", "ADC" }, { "BOT", "ADC" }, { "BOTTOM", "ADC" },
        { "SUP", "SUP" }, { "SUPP", "SUP" }, { "SUPPORT", "SUP" }, { "UTILITY", "SUP" }
    };

    internal string Theme { get; set; }
    internal bool Paused { get; set; }
    internal bool Muted { get; set; }
    internal bool AdOnly { get; set; }
    internal string DefaultSite { get; set; }
    internal bool LcuAutoFocus { get; set; }
    internal bool LcuMinimizeInGame { get; set; }
    internal bool LcuAutoAccept { get; set; }
    internal bool LiveHudEnabled { get; set; }
    internal bool LiveAutoPostGame { get; set; }
    internal bool LcuAutoMuteInGame { get; set; }
    internal bool LcuAutoHover { get; set; }
    internal Dictionary<string, string> LcuHoverChamps { get; set; }
    internal bool LcuAutoRequeue { get; set; }
    internal bool AutoRegionTheme { get; set; }
    internal int DefaultsVersion { get; set; }

    internal BlitzBlockSettings()
    {
        Theme = DefaultTheme;
        Paused = false;
        Muted = true;
        AdOnly = false;
        DefaultSite = DefaultExternalSite;
        LcuAutoFocus = true;
        LcuMinimizeInGame = false;
        LcuAutoAccept = true;
        LiveHudEnabled = true;
        LiveAutoPostGame = true;
        LcuAutoMuteInGame = true;
        LcuAutoHover = false;
        LcuHoverChamps = new Dictionary<string, string>(StringComparer.Ordinal);
        LcuAutoRequeue = false;
        AutoRegionTheme = false;
        DefaultsVersion = CurrentDefaultsVersion;
    }

    // One-time reset of the core/league toggles to the recommended defaults (theme, hover and sites kept).
    private void ApplyRecommendedDefaults()
    {
        var d = new BlitzBlockSettings();
        Paused = d.Paused;
        Muted = d.Muted;
        AdOnly = d.AdOnly;
        LcuAutoFocus = d.LcuAutoFocus;
        LcuMinimizeInGame = d.LcuMinimizeInGame;
        LcuAutoAccept = d.LcuAutoAccept;
        LcuAutoRequeue = d.LcuAutoRequeue;
        LcuAutoMuteInGame = d.LcuAutoMuteInGame;
        LiveHudEnabled = d.LiveHudEnabled;
        LiveAutoPostGame = d.LiveAutoPostGame;
        DefaultsVersion = CurrentDefaultsVersion;
    }

    internal static string NormalizeTheme(string theme)
    {
        if (String.IsNullOrWhiteSpace(theme)) return DefaultTheme;
        string trimmed = theme.Trim().ToLowerInvariant();
        return ValidThemes.Contains(trimmed) ? trimmed : DefaultTheme;
    }

    internal static string NormalizeSite(string site)
    {
        if (String.IsNullOrWhiteSpace(site)) return DefaultExternalSite;
        string trimmed = site.Trim().ToLowerInvariant();
        return ValidSites.Contains(trimmed) ? trimmed : DefaultExternalSite;
    }

    internal static string NormalizeHoverChampName(string raw)
    {
        if (String.IsNullOrWhiteSpace(raw)) return "";
        var sb = new StringBuilder(Math.Min(raw.Length, 40));
        for (int i = 0; i < raw.Length; i++)
        {
            char c = raw[i];
            if ((c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z') || (c >= '0' && c <= '9')
                || c == ' ' || c == '\'' || c == '.' || c == '-' || c == '&' || c == '_')
            {
                sb.Append(c);
            }
        }
        string clean = sb.ToString().Trim();
        if (clean.Length > 40) clean = clean.Substring(0, 40).TrimEnd();
        return clean;
    }

    internal static Dictionary<string, string> NormalizeHoverChamps(IDictionary<string, string> raw)
    {
        var result = new Dictionary<string, string>(StringComparer.Ordinal);
        if (raw == null) return result;
        foreach (var kv in raw)
        {
            if (String.IsNullOrWhiteSpace(kv.Key)) continue;
            string role;
            if (!RoleAliases.TryGetValue(kv.Key.Trim(), out role)) continue;
            string champ = NormalizeHoverChampName(kv.Value);
            if (!String.IsNullOrEmpty(champ))
                result[role] = champ;
            else
                result.Remove(role);
        }
        return result;
    }

    internal BlitzBlockSettings Clone()
    {
        return new BlitzBlockSettings
        {
            Theme = NormalizeTheme(Theme),
            Paused = Paused,
            Muted = Muted,
            AdOnly = AdOnly,
            DefaultSite = NormalizeSite(DefaultSite),
            LcuAutoFocus = LcuAutoFocus,
            LcuMinimizeInGame = LcuMinimizeInGame,
            LcuAutoAccept = LcuAutoAccept,
            LiveHudEnabled = LiveHudEnabled,
            LiveAutoPostGame = LiveAutoPostGame,
            LcuAutoMuteInGame = LcuAutoMuteInGame,
            LcuAutoHover = LcuAutoHover,
            LcuHoverChamps = NormalizeHoverChamps(LcuHoverChamps),
            LcuAutoRequeue = LcuAutoRequeue,
            AutoRegionTheme = AutoRegionTheme,
            DefaultsVersion = DefaultsVersion
        };
    }

    internal static BlitzBlockSettings Load(string root)
    {
        var defaults = new BlitzBlockSettings();
        if (String.IsNullOrEmpty(root)) return defaults;
        string path = Path.Combine(root, FileName);
        if (!File.Exists(path)) return defaults;
        try
        {
            var loaded = Parse(File.ReadAllText(path, Encoding.UTF8));
            if (loaded == null) return defaults;
            if (loaded.migrated) loaded.Save(root);
            return loaded;
        }
        catch (Exception error)
        {
            Trace.WriteLine("BlitzBlock settings load failed: " + error.Message);
            return defaults;
        }
    }

    internal static BlitzBlockSettings Parse(string json)
    {
        if (String.IsNullOrWhiteSpace(json)) return null;
        var raw = new JavaScriptSerializer().Deserialize<SettingsPayload>(json);
        if (raw == null) return null;
        var parsed = new BlitzBlockSettings
        {
            Theme = NormalizeTheme(raw.theme),
            Paused = raw.paused,
            Muted = raw.muted,
            AdOnly = raw.adOnly.HasValue ? raw.adOnly.Value : false,
            DefaultSite = NormalizeSite(raw.defaultSite),
            LcuAutoFocus = raw.lcuAutoFocus.HasValue ? raw.lcuAutoFocus.Value : true,
            LcuMinimizeInGame = raw.lcuMinimizeInGame.HasValue ? raw.lcuMinimizeInGame.Value : false,
            LcuAutoAccept = raw.lcuAutoAccept.HasValue ? raw.lcuAutoAccept.Value : false,
            LiveHudEnabled = raw.liveHudEnabled.HasValue ? raw.liveHudEnabled.Value : true,
            LiveAutoPostGame = raw.liveAutoPostGame.HasValue ? raw.liveAutoPostGame.Value : true,
            LcuAutoMuteInGame = raw.lcuAutoMuteInGame.HasValue ? raw.lcuAutoMuteInGame.Value : false,
            LcuAutoHover = raw.lcuAutoHover.HasValue ? raw.lcuAutoHover.Value : false,
            LcuHoverChamps = NormalizeHoverChamps(raw.lcuHoverChamps),
            LcuAutoRequeue = raw.lcuAutoRequeue.HasValue ? raw.lcuAutoRequeue.Value : false,
            AutoRegionTheme = raw.autoRegionTheme.HasValue ? raw.autoRegionTheme.Value : false,
            DefaultsVersion = raw.defaultsVersion.HasValue ? raw.defaultsVersion.Value : 0
        };
        if (parsed.DefaultsVersion < 1)
        {
            parsed.ApplyRecommendedDefaults();
            parsed.migrated = true;
        }
        if (parsed.DefaultsVersion < 2)
        {
            parsed.LcuAutoRequeue = false;
            parsed.DefaultsVersion = 2;
            parsed.migrated = true;
        }
        return parsed;
    }

    private bool migrated;

    internal string ToJson()
    {
        var payload = new SettingsPayload
        {
            theme = NormalizeTheme(Theme),
            paused = Paused,
            muted = Muted,
            adOnly = AdOnly,
            defaultSite = NormalizeSite(DefaultSite),
            lcuAutoFocus = LcuAutoFocus,
            lcuMinimizeInGame = LcuMinimizeInGame,
            lcuAutoAccept = LcuAutoAccept,
            liveHudEnabled = LiveHudEnabled,
            liveAutoPostGame = LiveAutoPostGame,
            lcuAutoMuteInGame = LcuAutoMuteInGame,
            lcuAutoHover = LcuAutoHover,
            lcuHoverChamps = NormalizeHoverChamps(LcuHoverChamps),
            lcuAutoRequeue = LcuAutoRequeue,
            autoRegionTheme = AutoRegionTheme,
            defaultsVersion = DefaultsVersion
        };
        return new JavaScriptSerializer().Serialize(payload);
    }

    internal void Save(string root)
    {
        if (String.IsNullOrEmpty(root)) return;
        try
        {
            string json = ToJson();
            BlitzLauncher.WriteAtomic(Path.Combine(root, FileName), stage => File.WriteAllText(stage, json, Encoding.UTF8));
        }
        catch (Exception error)
        {
            Trace.WriteLine("BlitzBlock settings save failed: " + error.Message);
        }
    }

    internal static string LoadCustomCss(string root)
    {
        if (String.IsNullOrEmpty(root)) return "";
        string path = Path.Combine(root, CustomCssFileName);
        if (!File.Exists(path)) return "";
        try
        {
            string css = File.ReadAllText(path, Encoding.UTF8);
            if (css.Length > 256 * 1024) return "";
            if (css.IndexOf("</style", StringComparison.OrdinalIgnoreCase) >= 0) return "";
            return css;
        }
        catch (IOException) { return ""; }
        catch (UnauthorizedAccessException) { return ""; }
    }

    internal static string EnsureCustomCssFile(string root)
    {
        if (String.IsNullOrEmpty(root)) return null;
        Directory.CreateDirectory(root);
        string path = Path.Combine(root, CustomCssFileName);
        if (!File.Exists(path))
        {
            File.WriteAllText(path,
                "/* BlitzBlock custom.css — saved changes reload automatically in Blitz. */\n",
                Encoding.UTF8);
        }
        return path;
    }

    private sealed class SettingsPayload
    {
        public string theme { get; set; }
        public bool paused { get; set; }
        public bool muted { get; set; }
        public bool? adOnly { get; set; }
        public string defaultSite { get; set; }
        public bool? lcuAutoFocus { get; set; }
        public bool? lcuMinimizeInGame { get; set; }
        public bool? lcuAutoAccept { get; set; }
        public bool? liveHudEnabled { get; set; }
        public bool? liveAutoPostGame { get; set; }
        public bool? lcuAutoMuteInGame { get; set; }
        public bool? lcuAutoHover { get; set; }
        public Dictionary<string, string> lcuHoverChamps { get; set; }
        public bool? lcuAutoRequeue { get; set; }
        public bool? autoRegionTheme { get; set; }
        public int? defaultsVersion { get; set; }
    }
}
