using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using OneEyeGod.Core;
using OneEyeGod.Core.Mind;

namespace OneEyeGod.Service;

/// <summary>
/// Deep data analysis over the owner's own files: CSV, TSV, JSON and plain logs. It computes real
/// statistics in code (never asking a model to guess numbers) and can write a self-contained HTML
/// chart - inline SVG, no outside scripts - that opens in any browser.
/// </summary>
public static class DataAnalysis
{
    public sealed record Result(string Text, string? ChartHtml, string Title);

    public static Result AnalyzeFile(string path, string? groupBy = null, bool chart = true)
    {
        var text = File.ReadAllText(path);
        return AnalyzeText(Path.GetFileName(path), text, groupBy, chart);
    }

    public static Result AnalyzeText(string name, string text, string? groupBy = null, bool chart = true)
    {
        var (cols, rows) = Parse(name, text);
        if (cols.Count == 0 || rows.Count == 0) return new($"No table could be read from {name}. It needs CSV/TSV with a header row, a JSON list of objects, or lines with numbers.", null, name);
        var b = new StringBuilder();
        b.Append($"{name}: {rows.Count} rows, {cols.Count} columns ({string.Join(", ", cols.Take(14))}{(cols.Count > 14 ? ", …" : "")}).\n");
        var numeric = new List<(string Col, List<double> Vals)>();
        foreach (var (i, col) in cols.Select((c, i) => (i, c)))
        {
            var vals = new List<double>(); var missing = 0; var cats = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            foreach (var r in rows)
            {
                var cell = i < r.Count ? r[i].Trim() : "";
                if (cell.Length == 0) { missing++; continue; }
                if (Num(cell) is { } d) vals.Add(d);
                cats[cell] = cats.GetValueOrDefault(cell) + 1;
            }
            if (vals.Count >= Math.Max(3, rows.Count / 3))
            {
                numeric.Add((col, vals));
                var sorted = vals.OrderBy(x => x).ToList();
                var mean = vals.Average(); var sd = Math.Sqrt(vals.Sum(x => (x - mean) * (x - mean)) / vals.Count);
                var q1 = Percentile(sorted, .25); var q3 = Percentile(sorted, .75); var iqr = q3 - q1;
                var outliers = iqr > 0 ? vals.Count(x => x < q1 - 1.5 * iqr || x > q3 + 1.5 * iqr) : 0;
                var head = vals.Take(Math.Max(1, vals.Count / 4)).Average(); var tail = vals.TakeLast(Math.Max(1, vals.Count / 4)).Average();
                var trend = head == 0 ? "" : tail > head * 1.05 ? $", rising (first quarter avg {Fmt(head)} → last {Fmt(tail)})" : tail < head * .95 ? $", falling (first quarter avg {Fmt(head)} → last {Fmt(tail)})" : ", roughly flat";
                b.Append($"- {col}: n={vals.Count}, mean {Fmt(mean)}, median {Fmt(Percentile(sorted, .5))}, min {Fmt(sorted[0])}, max {Fmt(sorted[^1])}, sd {Fmt(sd)}, total {Fmt(vals.Sum())}{(missing > 0 ? $", {missing} blank" : "")}{(outliers > 0 ? $", {outliers} outlier{(outliers == 1 ? "" : "s")}" : "")}{trend}.\n");
            }
            else if (cats.Count > 0 && cats.Count <= Math.Max(20, rows.Count / 2))
            {
                var top = cats.OrderByDescending(x => x.Value).Take(5).Select(x => $"{x.Key} ×{x.Value}");
                b.Append($"- {col}: {cats.Count} distinct{(missing > 0 ? $", {missing} blank" : "")}; most common: {string.Join(", ", top)}.\n");
            }
        }
        if (numeric.Count >= 2)
        {
            var (a, av) = numeric[0]; var (c, cv) = numeric[1]; var n = Math.Min(av.Count, cv.Count);
            if (n >= 4 && Correlation(av.Take(n).ToList(), cv.Take(n).ToList()) is { } r)
                b.Append($"- {a} vs {c}: correlation {r:0.00} ({(Math.Abs(r) > .7 ? "strong" : Math.Abs(r) > .4 ? "moderate" : "weak")} {(r >= 0 ? "together" : "opposite")}).\n");
        }
        // Group sums: the column the owner named, else the first category column with a numeric partner.
        var groupCol = groupBy is { Length: > 0 } g ? cols.FindIndex(x => string.Equals(x, g, StringComparison.OrdinalIgnoreCase)) : -1;
        if (groupCol < 0) groupCol = cols.FindIndex(x => numeric.All(n => n.Col != x));
        List<(string Key, double Sum, int Count)> groups = [];
        if (groupCol >= 0 && numeric.Count > 0)
        {
            var vi = cols.IndexOf(numeric[0].Col);
            groups = rows.GroupBy(r => groupCol < r.Count && r[groupCol].Trim().Length > 0 ? r[groupCol].Trim() : "(blank)")
                .Select(gr => (Key: gr.Key, Sum: gr.Sum(r => vi < r.Count ? Num(r[vi]) ?? 0 : 0), Count: gr.Count()))
                .OrderByDescending(x => x.Sum).Take(12).ToList();
            if (groups.Count > 1) b.Append($"- {numeric[0].Col} by {cols[groupCol]}: {string.Join("; ", groups.Take(8).Select(x => $"{x.Key} {Fmt(x.Sum)} ({x.Count} rows)"))}.\n");
        }
        string? html = null;
        if (chart && (groups.Count > 1 || numeric.Count > 0))
            html = Chart(name, groups.Count > 1 ? groups.Select(x => (x.Key, x.Sum)).ToList() : numeric[0].Vals.Take(60).Select((v, i) => ($"{i + 1}", v)).ToList(),
                groups.Count > 1 ? $"{numeric[0].Col} by {cols[groupCol]}" : numeric[0].Col, b.ToString());
        return new(b.ToString().TrimEnd(), html, name);
    }

    static double? Num(string s)
    {
        s = s.Trim().Trim('"').Replace(",", "").Replace("₹", "").Replace("$", "").TrimEnd('%');
        return double.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out var d) && double.IsFinite(d) ? d : null;
    }
    static string Fmt(double d) => Math.Abs(d) >= 10000 || d == Math.Truncate(d) && Math.Abs(d) >= 100 ? d.ToString("N0", CultureInfo.InvariantCulture) : d.ToString("0.##", CultureInfo.InvariantCulture);
    static double Percentile(List<double> sorted, double p) => sorted[Math.Clamp((int)Math.Round(p * (sorted.Count - 1)), 0, sorted.Count - 1)];
    static double? Correlation(List<double> a, List<double> b)
    {
        var ma = a.Average(); var mb = b.Average();
        var num = a.Zip(b).Sum(x => (x.First - ma) * (x.Second - mb));
        var den = Math.Sqrt(a.Sum(x => (x - ma) * (x - ma)) * b.Sum(x => (x - mb) * (x - mb)));
        return den == 0 ? null : num / den;
    }

    static (List<string> Cols, List<List<string>> Rows) Parse(string name, string text)
    {
        var ext = Path.GetExtension(name).ToLowerInvariant();
        if (ext == ".json" || text.TrimStart().StartsWith('['))
        {
            try
            {
                using var doc = JsonDocument.Parse(text);
                if (doc.RootElement.ValueKind == JsonValueKind.Array)
                {
                    var cols = new List<string>(); var rows = new List<List<string>>();
                    foreach (var item in doc.RootElement.EnumerateArray().Take(20000))
                    {
                        if (item.ValueKind != JsonValueKind.Object) continue;
                        foreach (var p in item.EnumerateObject()) if (!cols.Contains(p.Name)) cols.Add(p.Name);
                        rows.Add(cols.Select(c => item.TryGetProperty(c, out var v) ? v.ValueKind == JsonValueKind.String ? v.GetString() ?? "" : v.GetRawText() : "").ToList());
                    }
                    // Rows read before a column appeared are shorter; pad them to line up.
                    foreach (var r in rows) while (r.Count < cols.Count) r.Add("");
                    return (cols, rows);
                }
            }
            catch (JsonException) { }
        }
        var lines = text.Split('\n').Select(l => l.TrimEnd('\r')).Where(l => l.Trim().Length > 0).Take(50001).ToList();
        if (lines.Count == 0) return ([], []);
        var delim = ext == ".tsv" || lines[0].Contains('\t') ? '\t' : lines[0].Contains(';') && !lines[0].Contains(',') ? ';' : ',';
        if (lines[0].Contains(delim) || ext is ".csv" or ".tsv")
        {
            var cols = Split(lines[0], delim).Select((c, i) => c.Trim().Length > 0 ? c.Trim() : $"column{i + 1}").ToList();
            // A headerless file: every header cell is a number, so treat the first line as data.
            if (cols.All(c => Num(c) != null)) return (cols.Select((_, i) => $"value{i + 1}").ToList(), lines.Select(l => Split(l, delim)).ToList());
            return (cols, lines.Skip(1).Select(l => Split(l, delim)).ToList());
        }
        // A log or plain text: the first number on each line is the series.
        var nums = lines.Select(l => Regex.Match(l, @"-?\d[\d,]*\.?\d*")).Where(m => m.Success).Select(m => new List<string> { m.Value }).ToList();
        return nums.Count >= 3 ? (["value"], nums) : ([], []);
    }

    /// <summary>Splits one delimited line, honouring quoted cells with commas and doubled quotes inside.</summary>
    static List<string> Split(string line, char delim)
    {
        var cells = new List<string>(); var cur = new StringBuilder(); var quoted = false;
        for (var i = 0; i < line.Length; i++)
        {
            var ch = line[i];
            if (quoted)
            {
                if (ch == '"' && i + 1 < line.Length && line[i + 1] == '"') { cur.Append('"'); i++; }
                else if (ch == '"') quoted = false;
                else cur.Append(ch);
            }
            else if (ch == '"' && cur.Length == 0) quoted = true;
            else if (ch == delim) { cells.Add(cur.ToString()); cur.Clear(); }
            else cur.Append(ch);
        }
        cells.Add(cur.ToString()); return cells;
    }

    static string Chart(string title, List<(string Key, double Value)> bars, string series, string summary)
    {
        static string Esc(string s) => System.Net.WebUtility.HtmlEncode(s);
        var max = Math.Max(1e-9, bars.Max(x => Math.Abs(x.Value)));
        var w = Math.Max(640, bars.Count * 64); const int h = 360;
        var svg = new StringBuilder($"<svg width=\"{w}\" height=\"{h + 70}\" role=\"img\" aria-label=\"{Esc(series)}\">");
        for (var i = 0; i < bars.Count; i++)
        {
            var bh = (int)(Math.Abs(bars[i].Value) / max * (h - 40)); var x = 30 + i * 64; var y = h - bh;
            svg.Append($"<rect x=\"{x}\" y=\"{y}\" width=\"44\" height=\"{bh}\" rx=\"4\" fill=\"#f5b301\"/>");
            svg.Append($"<text x=\"{x + 22}\" y=\"{y - 6}\" text-anchor=\"middle\" fill=\"#eee\" font-size=\"12\">{Esc(Fmt(bars[i].Value))}</text>");
            svg.Append($"<text x=\"{x + 22}\" y=\"{h + 18}\" text-anchor=\"middle\" fill=\"#bbb\" font-size=\"11\">{Esc(bars[i].Key.Length > 14 ? bars[i].Key[..14] + "…" : bars[i].Key)}</text>");
        }
        svg.Append("</svg>");
        return $"<!doctype html><meta charset=\"utf-8\"><title>{Esc(title)} - ONE EYE GOD analysis</title>" +
            "<body style=\"background:#111;color:#eee;font-family:Segoe UI,system-ui,sans-serif;margin:32px\">" +
            $"<h1>{Esc(title)}</h1><h2>{Esc(series)}</h2>{svg}<pre style=\"white-space:pre-wrap;color:#ccc\">{Esc(summary)}</pre></body>";
    }
}

/// <summary>
/// What the PC is carrying right now, and giving memory back when it is tight. CPU is measured from
/// Windows' own counters over a short sample; the GPU line comes from nvidia-smi when it exists and
/// is left out honestly when it does not.
/// </summary>
public static class Resources
{
    [StructLayout(LayoutKind.Sequential)] struct MemoryStatus { public uint Length, Load; public ulong TotalPhys, AvailPhys, TotalPage, AvailPage, TotalVirt, AvailVirt, AvailExt; }
    [DllImport("kernel32.dll")] static extern bool GlobalMemoryStatusEx(ref MemoryStatus m);
    [DllImport("kernel32.dll")] static extern bool GetSystemTimes(out long idle, out long kernel, out long user);

    public static int MemoryLoadPercent()
    {
        var m = new MemoryStatus { Length = (uint)Marshal.SizeOf<MemoryStatus>() };
        return GlobalMemoryStatusEx(ref m) ? (int)m.Load : -1;
    }

    public static async Task<string> Snapshot(CancellationToken c = default)
    {
        var b = new StringBuilder();
        GetSystemTimes(out var i1, out var k1, out var u1); await Task.Delay(300, c); GetSystemTimes(out var i2, out var k2, out var u2);
        var total = (k2 - k1) + (u2 - u1); var cpu = total > 0 ? 100.0 * (total - (i2 - i1)) / total : 0;
        var m = new MemoryStatus { Length = (uint)Marshal.SizeOf<MemoryStatus>() }; GlobalMemoryStatusEx(ref m);
        var drive = new DriveInfo(Path.GetPathRoot(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile))!);
        b.Append($"CPU {cpu:0}% across {Environment.ProcessorCount} threads. RAM {m.Load}% used ({(m.TotalPhys - m.AvailPhys) / 1073741824.0:0.0} of {m.TotalPhys / 1073741824.0:0.0} GB). Drive {drive.Name} {drive.AvailableFreeSpace / 1e9:0} GB free of {drive.TotalSize / 1e9:0} GB. ONE EYE GOD itself is using {Environment.WorkingSet / 1048576} MB.\n");
        if (await Gpu(c) is { } gpu) b.Append(gpu + "\n");
        var top = Process.GetProcesses().Select(p => { var name = ""; try { name = p.ProcessName; return (name, Mb: p.WorkingSet64 / 1048576); } catch { return (name, Mb: 0L); } finally { p.Dispose(); } }).Where(x => x.name.Length > 0)
            .GroupBy(x => x.name).Select(g => (Name: g.Key, Mb: g.Sum(x => x.Mb))).OrderByDescending(x => x.Mb).Take(6);
        b.Append("Heaviest programs: " + string.Join(", ", top.Select(x => $"{x.Name} {x.Mb} MB")) + ".");
        return b.ToString();
    }

    static async Task<string?> Gpu(CancellationToken c)
    {
        try
        {
            using var p = Process.Start(new ProcessStartInfo("nvidia-smi", "--query-gpu=name,utilization.gpu,memory.used,memory.total,temperature.gpu --format=csv,noheader,nounits")
                { UseShellExecute = false, CreateNoWindow = true, RedirectStandardOutput = true, RedirectStandardError = true });
            if (p == null) return null;
            using var limit = CancellationTokenSource.CreateLinkedTokenSource(c); limit.CancelAfter(4000);
            var text = await p.StandardOutput.ReadToEndAsync(limit.Token); await p.WaitForExitAsync(limit.Token);
            var parts = text.Trim().Split(',').Select(x => x.Trim()).ToArray();
            return p.ExitCode == 0 && parts.Length >= 5 ? $"GPU {parts[0]}: {parts[1]}% busy, {parts[2]} of {parts[3]} MB video memory, {parts[4]}°C." : null;
        }
        catch (Exception e) when (e is System.ComponentModel.Win32Exception or OperationCanceledException or InvalidOperationException) { return null; }
    }

    /// <summary>Gives back what ONE EYE GOD itself is holding: its caches and a full collection. Never touches other programs.</summary>
    public static string TrimSelf()
    {
        var before = Environment.WorkingSet / 1048576;
        GC.Collect(GC.MaxGeneration, GCCollectionMode.Aggressive, true, true); GC.WaitForPendingFinalizers();
        return $"ONE EYE GOD's own memory went from {before} MB to {Environment.WorkingSet / 1048576} MB.";
    }
}

/// <summary>
/// Learns the owner's rhythm from what they asked ONE EYE GOD for - never from inside other apps.
/// It predicts the likely next request from sequences and time of day, and only prepares for it
/// (warming the model, having the plan ready); it never starts a big job unasked.
/// </summary>
public static class Habits
{
    public sealed record Guess(string Intent, double Confidence, int Seen, string Why);

    public static Guess? Predict(IReadOnlyList<(DateTimeOffset At, string Intent)> history, DateTimeOffset now)
    {
        if (history.Count < 8) return null;
        var last = history[^1].Intent;
        var next = new Dictionary<string, int>();
        for (var i = 0; i + 1 < history.Count; i++) if (history[i].Intent == last) next[history[i + 1].Intent] = next.GetValueOrDefault(history[i + 1].Intent) + 1;
        Guess? best = null;
        if (next.Count > 0)
        {
            var top = next.OrderByDescending(x => x.Value).First(); var all = next.Values.Sum();
            if (top.Value >= 3) best = new(top.Key, (double)top.Value / all, top.Value, $"after “{last}” you asked for this {top.Value} of {all} times");
        }
        var hour = history.Where(x => Math.Abs(x.At.LocalDateTime.Hour - now.LocalDateTime.Hour) <= 1).GroupBy(x => x.Intent)
            .Select(g => (Intent: g.Key, Count: g.Count(), Days: g.Select(x => x.At.LocalDateTime.Date).Distinct().Count()))
            .Where(x => x.Days >= 3).OrderByDescending(x => x.Count).FirstOrDefault();
        if (hour.Intent != null && (best == null || hour.Count > best.Seen))
        {
            var inWindow = history.Count(x => Math.Abs(x.At.LocalDateTime.Hour - now.LocalDateTime.Hour) <= 1);
            var guess = new Guess(hour.Intent, inWindow == 0 ? 0 : (double)hour.Count / inWindow, hour.Count, $"around this time on {hour.Days} different days");
            if (best == null || guess.Confidence > best.Confidence) best = guess;
        }
        return best is { Confidence: >= .35 } ? best : null;
    }

    public static List<(DateTimeOffset At, string Intent)> History(Kernel k, int days = 60) =>
        k.Db.Query("SELECT at,text FROM turns WHERE who='owner' AND session<>'screen' AND at>$from ORDER BY at,id", new { from = k.Clock.Now.AddDays(-days) },
            r => (At: r.Time("at"), Text: r.Str("text"))).Select(x => (x.At, Intent: Router.Read(x.Text)?.Name ?? "deep")).ToList();

    public static Guess? Next(Kernel k) => Predict(History(k), k.Clock.Now);

    /// <summary>Prepares quietly for the likely next request. Preparation only: nothing opens, sends or changes.</summary>
    public static string Prepare(Kernel k)
    {
        var guess = Next(k);
        if (guess == null) return "Not enough of a pattern yet to predict the next request. I learn from what you ask me, day by day.";
        if (guess.Intent is "deep" or "ideas" or "knowledge") k.Local.Warm();
        return $"Likely next: {guess.Intent} ({guess.Confidence:P0}, {guess.Why}). I've prepared for it quietly - model warm, plan ready - but I won't start anything until you ask.";
    }
}

/// <summary>
/// Cross-platform synchronisation through a folder the owner already syncs (OneDrive, Google Drive,
/// a USB stick): memory, settings that are safe to share, workflows and open tasks travel as one
/// JSON file. Secrets never travel - keys stay encrypted on the PC that holds them. Import merges:
/// a fact that contradicts a better-supported one is held back and reported, never silently applied.
/// </summary>
public static class SyncData
{
    public const string FileName = "one-eye-god-sync.json";
    static readonly string[] SafeSettings = ["lang", "address", "about", "city", "profile", "cadence.days", "mind.prefer", "mind.route", "vision.mode", "vision.seconds", "youtube.favorite", "permission.full"];

    public static string? Folder(Kernel k, string? given)
    {
        var f = given is { Length: > 0 } ? given : k.Settings.Get("sync.folder");
        return string.IsNullOrWhiteSpace(f) ? null : Path.GetFullPath(Environment.ExpandEnvironmentVariables(f.Trim().Trim('"')));
    }

    public static string Export(Kernel k, string folder)
    {
        Directory.CreateDirectory(folder);
        var facts = k.Memory.Entities().SelectMany(e => k.Memory.About(e.Id).Select(f => new { entity = e.Name, kind = e.Kind, key = f.Key, value = f.Value, certainty = f.Certainty.ToString(), confidence = f.Confidence, updated = f.Updated })).ToList();
        var settings = k.Settings.All().Where(x => SafeSettings.Contains(x.Key) || x.Key.StartsWith("workspace.")).ToDictionary(x => x.Key, x => x.Value);
        var body = new JsonObject
        {
            ["app"] = "ONE EYE GOD", ["version"] = 1, ["exportedAt"] = k.Clock.Now.ToString("O"), ["device"] = Environment.MachineName,
            ["facts"] = JsonNode.Parse(Json.Write(facts)), ["settings"] = JsonNode.Parse(Json.Write(settings)),
            ["workflows"] = JsonNode.Parse(Json.Write(k.Workflows.All().Select(w => new { w.Name, w.Steps }))),
            ["tasks"] = JsonNode.Parse(Json.Write(k.Work.All().Select(t => new { t.Title, t.Stage, t.Estimate, t.Due }))),
        };
        var file = Path.Combine(folder, FileName);
        File.WriteAllText(file, body.ToJsonString(new JsonSerializerOptions { WriteIndented = true }));
        k.Settings.Set("sync.folder", folder, Origin.Owner); k.Settings.Set("sync.last", k.Clock.Now.ToString("O"), Origin.Owner);
        return $"Synced out to {file}: {facts.Count} remembered facts, {settings.Count} settings, {k.Workflows.All().Count} workflows, {k.Work.All().Count} open tasks. No keys or secrets travel - they stay on this PC.";
    }

    static string? Str(JsonNode? n) { try { return n?.GetValue<string>(); } catch (InvalidOperationException) { return n?.ToString(); } }

    public static string Import(Kernel k, string folder)
    {
        var file = Path.Combine(folder, FileName);
        if (!File.Exists(file)) return $"NOT DONE. There is no {FileName} in {folder} yet. Export from the other device first, or give me the folder it synced to.";
        JsonObject body;
        try { body = JsonNode.Parse(File.ReadAllText(file)) as JsonObject ?? throw new JsonException("not an object"); }
        catch (JsonException) { return "NOT DONE. That sync file can't be read; it may still be downloading. Try again in a minute."; }
        int learned = 0, held = 0, settings = 0, workflows = 0, tasks = 0;
        if (body["facts"] is JsonArray facts)
            foreach (var f in facts.OfType<JsonObject>())
            {
                var name = Str(f["entity"]); var key = Str(f["key"]); var value = Str(f["value"]);
                if (name == null || key == null || value == null) continue;
                if (Regex.IsMatch(key + " " + value, @"password|passcode|otp|\bcvv\b|api.?key|secret", RegexOptions.IgnoreCase)) continue;
                var e = k.Memory.Find(name) ?? k.Memory.Entity(Str(f["kind"]) ?? "topic", name);
                var (_, conflict) = k.Memory.Learn(e.Id, key, value, Certainty.Proposed, .8, Origin.Model, $"sync from {Str(body["device"]) ?? "another device"}");
                if (conflict != null) held++; else learned++;
            }
        if (body["settings"] is JsonObject set)
            foreach (var (key, value) in set)
                if ((SafeSettings.Contains(key) || key.StartsWith("workspace.")) && Str(value) is { } v) { k.Settings.Set(key, v, Origin.Owner); settings++; }
        if (body["workflows"] is JsonArray flows)
            foreach (var w in flows.OfType<JsonObject>())
                if (Str(w["name"]) is { } n && w["steps"] is JsonArray steps && k.Workflows.Find(n) == null)
                { k.Workflows.Save(n, steps.Select(s => Str(s) ?? "").Where(s => s.Length > 0).ToArray()); workflows++; }
        if (body["tasks"] is JsonArray list)
            foreach (var t in list.OfType<JsonObject>())
                if (Str(t["title"]) is { Length: > 0 } title && k.Work.All(false).All(x => !string.Equals(x.Title, title, StringComparison.OrdinalIgnoreCase)))
                { k.Work.Add(title, Str(t["stage"]) ?? "general", minutes: t["estimate"]?.GetValue<int>(), due: DateTimeOffset.TryParse(Str(t["due"]), out var d) ? d : null, certainty: Certainty.Proposed, source: "sync"); tasks++; }
        k.Settings.Set("sync.folder", folder, Origin.Owner); k.Settings.Set("sync.last", k.Clock.Now.ToString("O"), Origin.Owner);
        return $"Synced in from {Str(body["device"]) ?? "another device"} ({Str(body["exportedAt"]) ?? "unknown time"}): {learned} facts learned{(held > 0 ? $", {held} held back because they contradict what I already know better - ask me and I'll show them" : "")}, {settings} settings, {workflows} workflows, {tasks} tasks added. Nothing was overwritten silently.";
    }

    public static string Status(Kernel k, string? given)
    {
        var folder = Folder(k, given);
        if (folder == null) return "Sync isn't set up. Give me a folder you already sync - OneDrive, Google Drive, or a USB folder - and I'll keep memory, settings, workflows and tasks the same across your PC and phone. Secrets never travel.";
        var file = Path.Combine(folder, FileName);
        return File.Exists(file)
            ? $"Sync folder: {folder}. Last sync file there: {new FileInfo(file).LastWriteTime:d MMM yyyy h:mm tt}, {new FileInfo(file).Length / 1024} KB. Say export to write this PC's memory there, import to merge what's there into this PC."
            : $"Sync folder: {folder}, but no sync file there yet. Say export and I'll write one.";
    }
}

/// <summary>
/// Which neural network does which job, said plainly: text thinking (local Gemma on the GPU or the
/// owner's cloud model), vision (cloud vision, falling back to the local model, then OCR), voice
/// (Gemini live or the offline voices), and hearing (local speech recognition). Routing follows the
/// owner's settings; private material stays on this PC unless they allowed otherwise.
/// </summary>
public static class NeuralRoute
{
    public static string Describe(Kernel k)
    {
        var local = k.Local.Available ? k.Local.Running ? "local model loaded on the GPU" : "local model ready, loads when needed" : "no local model installed";
        var cloud = k.Cloud.Available ? $"cloud model {k.Cloud.Model(k.Cloud.Chosen)} via {k.Cloud.Chosen.Name}" : "cloud thinking off or not set up";
        var prefer = k.Settings.Get("mind.prefer", "local"); var route = k.Settings.Get("mind.route", "auto");
        var vision = k.Cloud.Available ? "cloud vision model" : k.Local.Available ? "local model (cloud vision off)" : "OCR only";
        var voice = k.Secrets.Has("gemini") ? "Gemini live voice, offline voices as backup" : "offline voices on this PC";
        return $"Thinking: {local}; {cloud}. Routing is {route} (preference: {prefer}) - quick work stays local, deep work may use the stronger model, private material stays on this PC{(k.Settings.Flag("cloud.private") ? " unless you allowed cloud to see it, which you have" : "")}. Vision: {vision}. Voice: {voice}. Hearing: local speech recognition on this PC.";
    }

    /// <summary>Who should look at a picture: cloud first when allowed, then the local model. Null means OCR only.</summary>
    public static string? Vision(Kernel k) => k.Cloud.Available ? "cloud" : k.Local.Available ? "local" : null;
}
