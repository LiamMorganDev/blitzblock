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

    private static readonly HashSet<string> ValidThemes = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
    {
        "blitz", "blitzblock", "dracula", "emerald", "oled",
        "hextech", "nord", "crimson", "amber", "mocha"
    };

    private static readonly HashSet<string> ValidSites = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
    {
        "opgg", "ugg", "lolalytics", "deeplol"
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

    internal BlitzBlockSettings()
    {
        Theme = DefaultTheme;
        Paused = false;
        Muted = false;
        AdOnly = false;
        DefaultSite = DefaultExternalSite;
        LcuAutoFocus = true;
        LcuMinimizeInGame = false;
        LcuAutoAccept = false;
        LiveHudEnabled = true;
        LiveAutoPostGame = true;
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

    internal static BlitzBlockSettings Load(string root)
    {
        var defaults = new BlitzBlockSettings();
        if (String.IsNullOrEmpty(root)) return defaults;
        string path = Path.Combine(root, FileName);
        if (!File.Exists(path)) return defaults;
        try
        {
            return Parse(File.ReadAllText(path, Encoding.UTF8)) ?? defaults;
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
        return new BlitzBlockSettings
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
            LiveAutoPostGame = raw.liveAutoPostGame.HasValue ? raw.liveAutoPostGame.Value : true
        };
    }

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
            liveAutoPostGame = LiveAutoPostGame
        };
        return new JavaScriptSerializer().Serialize(payload);
    }

    internal void Save(string root)
    {
        if (String.IsNullOrEmpty(root)) return;
        string destination = Path.Combine(root, FileName);
        Directory.CreateDirectory(root);
        string stage = destination + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            File.WriteAllText(stage, ToJson(), Encoding.UTF8);
            if (File.Exists(destination)) File.Replace(stage, destination, null);
            else File.Move(stage, destination);
        }
        catch (Exception error)
        {
            Trace.WriteLine("BlitzBlock settings save failed: " + error.Message);
        }
        finally
        {
            if (File.Exists(stage))
            {
                try { File.Delete(stage); } catch (IOException) {}
            }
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
    }
}
