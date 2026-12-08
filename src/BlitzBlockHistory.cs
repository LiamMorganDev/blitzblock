using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Web.Script.Serialization;

internal static class BlitzBlockHistory
{
    internal const string FileName = "encounters.json";
    internal const string InsightsFileName = "insights.json";
    private const int MaxMatchesPerProfile = 2000;
    private static readonly object FileLock = new object();

    private static JavaScriptSerializer NewSerializer()
    {
        return new JavaScriptSerializer { MaxJsonLength = Int32.MaxValue };
    }

    internal static string NormalizeProfileKey(string key)
    {
        if (String.IsNullOrWhiteSpace(key)) return "";
        string trimmed = key.Trim().ToLowerInvariant();
        if (trimmed.Length > 140) trimmed = trimmed.Substring(0, 140);
        return trimmed;
    }

    internal static string GetFilePath(string root, string fileName = FileName)
    {
        if (String.IsNullOrEmpty(root)) return null;
        return Path.Combine(root, String.IsNullOrEmpty(fileName) ? FileName : fileName);
    }

    internal static string EnsureFile(string root, string fileName = FileName)
    {
        string path = GetFilePath(root, fileName);
        if (String.IsNullOrEmpty(path)) return null;
        lock (FileLock)
        {
            Directory.CreateDirectory(root);
            if (!File.Exists(path))
                WriteStoreLocked(path, NewEmptyStore());
            return path;
        }
    }

    internal static string LoadProfileJson(string root, string profileKey, string fileName = FileName)
    {
        string key = NormalizeProfileKey(profileKey);
        string path = GetFilePath(root, fileName) ?? "";
        var matches = new Dictionary<string, object>();

        if (!String.IsNullOrEmpty(key) && !String.IsNullOrEmpty(path))
        {
            lock (FileLock)
            {
                var store = ReadStoreLocked(path);
                var profiles = GetMap(store, "profiles");
                var profile = GetMap(profiles, key);
                var storedMatches = GetMap(profile, "matches");
                if (storedMatches != null)
                {
                    foreach (var kv in storedMatches) matches[kv.Key] = kv.Value;
                }
            }
        }

        var result = new Dictionary<string, object>();
        result["profileKey"] = key;
        result["matches"] = matches;
        result["filePath"] = path;
        return NewSerializer().Serialize(result);
    }

    internal static string LoadAllJson(string root, string fileName = FileName)
    {
        string path = GetFilePath(root, fileName) ?? "";
        var profilesOut = new Dictionary<string, object>();
        if (!String.IsNullOrEmpty(path))
        {
            lock (FileLock)
            {
                var store = ReadStoreLocked(path);
                var profiles = GetMap(store, "profiles");
                if (profiles != null)
                {
                    foreach (var kv in profiles)
                    {
                        var prof = kv.Value as Dictionary<string, object>;
                        var matches = GetMap(prof, "matches");
                        if (matches != null && matches.Count > 0)
                            profilesOut[kv.Key] = matches;
                    }
                }
            }
        }
        var result = new Dictionary<string, object>();
        result["profiles"] = profilesOut;
        return NewSerializer().Serialize(result);
    }

    internal static int MergeMatches(string root, string profileKey, Dictionary<string, object> incomingMatches, string fileName = FileName)
    {
        string key = NormalizeProfileKey(profileKey);
        string path = GetFilePath(root, fileName);
        if (String.IsNullOrEmpty(key) || String.IsNullOrEmpty(path) || incomingMatches == null || incomingMatches.Count == 0)
            return 0;

        lock (FileLock)
        {
            Directory.CreateDirectory(root);
            var store = ReadStoreLocked(path);
            if (store == null) return 0;
            var profiles = GetMap(store, "profiles");
            if (profiles == null)
            {
                profiles = new Dictionary<string, object>();
                store["profiles"] = profiles;
            }
            var profile = GetMap(profiles, key);
            if (profile == null)
            {
                profile = new Dictionary<string, object>();
                profiles[key] = profile;
            }
            var matches = GetMap(profile, "matches");
            if (matches == null)
            {
                matches = new Dictionary<string, object>();
                profile["matches"] = matches;
            }

            bool changed = false;
            foreach (var kv in incomingMatches)
            {
                if (String.IsNullOrWhiteSpace(kv.Key) || kv.Value == null) continue;
                if (!matches.ContainsKey(kv.Key))
                {
                    matches[kv.Key] = kv.Value;
                    changed = true;
                }
                else
                {
                    var existingObj = matches[kv.Key] as Dictionary<string, object>;
                    var incomingObj = kv.Value as Dictionary<string, object>;
                    if (existingObj != null && incomingObj != null)
                    {
                        foreach (var fk in incomingObj)
                        {
                            if (fk.Value == null) continue;
                            if (!existingObj.ContainsKey(fk.Key) || existingObj[fk.Key] == null)
                            {
                                existingObj[fk.Key] = fk.Value;
                                changed = true;
                            }
                        }
                    }
                }
            }

            if (matches.Count > MaxMatchesPerProfile)
            {
                TrimOldestLocked(matches, MaxMatchesPerProfile);
                changed = true;
            }

            if (changed) WriteStoreLocked(path, store);
            return matches.Count;
        }
    }

    private static void TrimOldestLocked(Dictionary<string, object> matches, int maxCount)
    {
        var ordered = new List<KeyValuePair<string, long>>(matches.Count);
        foreach (var kv in matches)
        {
            long ts = 0;
            var obj = kv.Value as Dictionary<string, object>;
            if (obj != null && obj.ContainsKey("t") && obj["t"] != null)
            {
                try { ts = Convert.ToInt64(obj["t"]); }
                catch { ts = 0; }
            }
            ordered.Add(new KeyValuePair<string, long>(kv.Key, ts));
        }
        ordered.Sort((a, b) => a.Value.CompareTo(b.Value));
        int removeCount = matches.Count - maxCount;
        for (int i = 0; i < removeCount && i < ordered.Count; i++)
            matches.Remove(ordered[i].Key);
    }

    private static Dictionary<string, object> NewEmptyStore()
    {
        var store = new Dictionary<string, object>();
        store["version"] = 1;
        store["profiles"] = new Dictionary<string, object>();
        return store;
    }

    private static Dictionary<string, object> ReadStoreLocked(string path)
    {
        if (!File.Exists(path)) return NewEmptyStore();
        try
        {
            string raw = File.ReadAllText(path, Encoding.UTF8);
            if (String.IsNullOrWhiteSpace(raw)) return NewEmptyStore();
            return NewSerializer().DeserializeObject(raw) as Dictionary<string, object>;
        }
        catch (Exception error)
        {
            Trace.WriteLine("BlitzBlock encounters load failed: " + error.Message);
            return null;
        }
    }

    private static void WriteStoreLocked(string destination, Dictionary<string, object> store)
    {
        try
        {
            string json = NewSerializer().Serialize(store);
            BlitzLauncher.WriteAtomic(destination, stage => File.WriteAllText(stage, json, Encoding.UTF8));
        }
        catch (Exception error)
        {
            Trace.WriteLine("BlitzBlock encounters save failed: " + error.Message);
        }
    }

    private static Dictionary<string, object> GetMap(Dictionary<string, object> map, string key)
    {
        object value;
        return map != null && map.TryGetValue(key, out value) ? value as Dictionary<string, object> : null;
    }
}
