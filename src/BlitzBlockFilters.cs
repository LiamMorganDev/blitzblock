using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.Script.Serialization;

internal sealed class BlitzBlockFilters
{
    private const string FilterReleaseApi = "https://api.github.com/repos/LiamMorganDev/blitzblock/releases/tags/filters";
    private const string ReleaseRoot = "https://github.com/LiamMorganDev/blitzblock/releases/download/";
    internal const string AssetName = "filters.json";
    private const int MaxFilterBytes = 256 * 1024;

    internal int Version { get; private set; }
    internal string[] Domains { get; private set; }
    internal string[] BlockedUrls { get; private set; }
    internal string Css { get; private set; }

    internal string[] AllBlockedUrlPatterns()
    {
        var patterns = new List<string>(BlockedUrls.Length + Domains.Length * 2);
        foreach (string url in BlockedUrls)
            if (!String.IsNullOrEmpty(url)) patterns.Add(url);
        foreach (string domain in Domains)
        {
            if (String.IsNullOrEmpty(domain)) continue;
            patterns.Add("*://" + domain + "/*");
            patterns.Add("*://*." + domain + "/*");
        }
        return patterns.ToArray();
    }

    internal static BlitzBlockFilters Load(string root)
    {
        BlitzBlockFilters bundled = LoadBundled();
        if (String.IsNullOrEmpty(root)) return bundled;
        string cachedPath = Path.Combine(root, AssetName);
        if (!File.Exists(cachedPath)) return bundled;
        try
        {
            BlitzBlockFilters cached = Parse(File.ReadAllText(cachedPath, Encoding.UTF8));
            if (cached != null && cached.Version >= bundled.Version) return cached;
        }
        catch (Exception error)
        {
            Trace.WriteLine("Cached filters.json ignored: " + error.Message);
        }
        return bundled;
    }

    internal static BlitzBlockFilters LoadBundled()
    {
        using (Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(AssetName))
        {
            if (stream == null) throw new InvalidOperationException("Bundled filters.json resource is missing.");
            using (var reader = new StreamReader(stream, Encoding.UTF8))
            {
                BlitzBlockFilters parsed = Parse(reader.ReadToEnd());
                if (parsed == null) throw new InvalidOperationException("Bundled filters.json is invalid.");
                return parsed;
            }
        }
    }

    internal static BlitzBlockFilters Parse(string json)
    {
        if (String.IsNullOrWhiteSpace(json)) return null;
        var data = new JavaScriptSerializer { MaxJsonLength = MaxFilterBytes * 2 }.Deserialize<FilterPayload>(json);
        if (data == null || data.version <= 0 || data.domains == null || data.css == null) return null;

        var domains = new List<string>();
        foreach (string domain in data.domains)
        {
            string trimmed = (domain ?? "").Trim().ToLowerInvariant();
            if (Regex.IsMatch(trimmed, @"^[a-z0-9.-]+\.[a-z]{2,}$"))
                domains.Add(trimmed);
        }

        var urls = new List<string>();
        if (data.blockedUrls != null)
        {
            foreach (string pattern in data.blockedUrls)
            {
                string trimmed = (pattern ?? "").Trim();
                if (!String.IsNullOrEmpty(trimmed) && trimmed.Length <= 256)
                    urls.Add(trimmed);
            }
        }

        var cssLines = new List<string>();
        foreach (string rule in data.css)
        {
            if (String.IsNullOrWhiteSpace(rule)) continue;
            if (rule.IndexOf("</style", StringComparison.OrdinalIgnoreCase) >= 0) return null;
            cssLines.Add(rule);
        }
        if (domains.Count == 0 && cssLines.Count == 0 && urls.Count == 0) return null;

        return new BlitzBlockFilters
        {
            Version = data.version,
            Domains = domains.ToArray(),
            BlockedUrls = urls.ToArray(),
            Css = String.Join("\n", cssLines.ToArray())
        };
    }

    internal static bool FindUpdate(string releaseJson, out string url, out string digest)
    {
        url = null;
        digest = null;
        var release = new JavaScriptSerializer().Deserialize<ReleasePayload>(releaseJson);
        if (release == null || release.draft || release.assets == null || String.IsNullOrEmpty(release.tag_name))
            return false;

        foreach (AssetPayload asset in release.assets)
        {
            if (asset == null || asset.name != AssetName ||
                asset.browser_download_url != ReleaseRoot + release.tag_name + "/" + AssetName ||
                asset.size <= 0 || asset.size > MaxFilterBytes ||
                String.IsNullOrEmpty(asset.digest) ||
                !Regex.IsMatch(asset.digest, "^sha256:[0-9a-f]{64}$"))
                continue;
            url = asset.browser_download_url;
            digest = asset.digest.Substring(7);
            return true;
        }
        return false;
    }

    internal static BlitzBlockFilters TryFetchUpdate(string root, BlitzBlockFilters current)
    {
        if (String.IsNullOrEmpty(root) || current == null) return null;
        try
        {
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            using (var client = new FilterClient())
            {
                string url, digest;
                if (!FindUpdate(client.DownloadString(FilterReleaseApi), out url, out digest))
                    return null;

                byte[] bytes = client.DownloadData(url);
                if (bytes == null || bytes.Length == 0 || bytes.Length > MaxFilterBytes)
                    return null;
                if (!MatchesDigest(bytes, digest))
                    return null;

                string text = Encoding.UTF8.GetString(bytes);
                BlitzBlockFilters updated = Parse(text);
                if (updated == null || updated.Version <= current.Version)
                    return null;

                SaveAtomic(Path.Combine(root, AssetName), bytes);
                return updated;
            }
        }
        catch (Exception error)
        {
            Trace.WriteLine("Filter update check failed: " + error.Message);
            return null;
        }
    }

    private static bool MatchesDigest(byte[] bytes, string expected)
    {
        using (var sha = SHA256.Create())
            return BitConverter.ToString(sha.ComputeHash(bytes)).Replace("-", "").ToLowerInvariant() == expected;
    }

    private static void SaveAtomic(string destination, byte[] bytes)
    {
        string directory = Path.GetDirectoryName(destination);
        if (!String.IsNullOrEmpty(directory)) Directory.CreateDirectory(directory);
        string stage = destination + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            File.WriteAllBytes(stage, bytes);
            if (File.Exists(destination)) File.Replace(stage, destination, null);
            else File.Move(stage, destination);
        }
        finally
        {
            if (File.Exists(stage))
            {
                try { File.Delete(stage); } catch (IOException) {}
            }
        }
    }

    private sealed class FilterClient : WebClient
    {
        internal FilterClient()
        {
            Headers[HttpRequestHeader.UserAgent] = "BlitzBlock";
        }

        protected override WebRequest GetWebRequest(Uri address)
        {
            var request = (HttpWebRequest)base.GetWebRequest(address);
            request.Timeout = 3500;
            request.ReadWriteTimeout = 3500;
            return request;
        }
    }

    private sealed class FilterPayload
    {
        public int version { get; set; }
        public List<string> domains { get; set; }
        public List<string> blockedUrls { get; set; }
        public List<string> css { get; set; }
    }

    private sealed class ReleasePayload
    {
        public string tag_name { get; set; }
        public bool draft { get; set; }
        public List<AssetPayload> assets { get; set; }
    }

    private sealed class AssetPayload
    {
        public string name { get; set; }
        public string browser_download_url { get; set; }
        public string digest { get; set; }
        public int size { get; set; }
    }
}
