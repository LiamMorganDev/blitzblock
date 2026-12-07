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

    private static readonly HashSet<string> ValidThemes = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
    {
        "blitz", "blitzblock", "dracula", "emerald", "oled"
    };

    internal string Theme { get; set; }
    internal bool Paused { get; set; }
    internal bool Muted { get; set; }

    internal BlitzBlockSettings()
    {
        Theme = DefaultTheme;
        Paused = false;
        Muted = false;
    }

    internal static string NormalizeTheme(string theme)
    {
        if (String.IsNullOrWhiteSpace(theme)) return DefaultTheme;
        string trimmed = theme.Trim().ToLowerInvariant();
        return ValidThemes.Contains(trimmed) ? trimmed : DefaultTheme;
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
            Muted = raw.muted
        };
    }

    internal string ToJson()
    {
        var payload = new SettingsPayload
        {
            theme = NormalizeTheme(Theme),
            paused = Paused,
            muted = Muted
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
    }
}
