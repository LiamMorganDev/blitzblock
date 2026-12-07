using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.Script.Serialization;

internal static class BlitzBlockNotes
{
    internal const string FileName = "notes.json";
    private const int MaxNoteLength = 16 * 1024;
    private const int MaxEntries = 500;
    private static readonly Regex KeyPattern = new Regex(@"^[a-z0-9_'\-]{1,40}::[a-z0-9_'\-]{1,40}$", RegexOptions.Compiled);

    internal static string NormalizeKey(string raw)
    {
        if (String.IsNullOrWhiteSpace(raw)) return null;
        string key = raw.Trim().ToLowerInvariant();
        return KeyPattern.IsMatch(key) ? key : null;
    }

    internal static Dictionary<string, string> Load(string root)
    {
        var result = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        if (String.IsNullOrEmpty(root)) return result;
        string path = Path.Combine(root, FileName);
        if (!File.Exists(path)) return result;
        try
        {
            string raw = File.ReadAllText(path, Encoding.UTF8);
            var map = new JavaScriptSerializer { MaxJsonLength = Int32.MaxValue }.DeserializeObject(raw) as Dictionary<string, object>;
            if (map == null) return result;
            foreach (KeyValuePair<string, object> kv in map)
            {
                if (result.Count >= MaxEntries) break;
                string key = NormalizeKey(kv.Key);
                string val = kv.Value as string;
                if (key == null || String.IsNullOrWhiteSpace(val)) continue;
                result[key] = val.Length > MaxNoteLength ? val.Substring(0, MaxNoteLength) : val;
            }
        }
        catch (Exception error)
        {
            Trace.WriteLine("BlitzBlock notes load failed: " + error.Message);
        }
        return result;
    }

    internal static bool SetNote(string root, Dictionary<string, string> notes, string rawKey, string text)
    {
        if (notes == null) return false;
        string key = NormalizeKey(rawKey);
        if (key == null) return false;
        string cleaned = text == null ? "" : text;
        if (cleaned.Length > MaxNoteLength) cleaned = cleaned.Substring(0, MaxNoteLength);
        if (String.IsNullOrWhiteSpace(cleaned))
        {
            notes.Remove(key);
        }
        else
        {
            if (!notes.ContainsKey(key) && notes.Count >= MaxEntries) return false;
            notes[key] = cleaned;
        }
        Save(root, notes);
        return true;
    }

    internal static void Save(string root, Dictionary<string, string> notes)
    {
        if (String.IsNullOrEmpty(root) || notes == null) return;
        string destination = Path.Combine(root, FileName);
        Directory.CreateDirectory(root);
        string stage = destination + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            string json = new JavaScriptSerializer { MaxJsonLength = Int32.MaxValue }.Serialize(notes);
            File.WriteAllText(stage, json, Encoding.UTF8);
            if (File.Exists(destination)) File.Replace(stage, destination, null);
            else File.Move(stage, destination);
        }
        catch (Exception error)
        {
            Trace.WriteLine("BlitzBlock notes save failed: " + error.Message);
        }
        finally
        {
            if (File.Exists(stage))
            {
                try { File.Delete(stage); } catch (IOException) {}
            }
        }
    }
}
