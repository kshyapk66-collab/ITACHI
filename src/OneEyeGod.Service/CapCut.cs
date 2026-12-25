using System.Diagnostics;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace OneEyeGod.Service;

/// <summary>
/// CapCut MCP client. CapCut has no public API, so community MCP servers (built on the
/// Apache-2.0 VectCutAPI engine) generate CapCut draft projects on disk. ONE EYE GOD speaks
/// MCP over stdio to such a server, builds the draft (clips, text, captions, music),
/// then opens it in the real CapCut app to finish frame by frame, preview and export.
/// If no server is installed, the normal editor-driving path stays as fallback.
/// </summary>
public static class CapCut
{
    // Server command can be changed in settings (capcut.mcp.command); default is the
    // npm CapCut MCP server, which needs Node.js and a running VectCutAPI backend.
    public static string Command(Kernel k) =>
        k.Settings.Get("capcut.mcp.command") is { Length: > 0 } c ? c : "npx -y capcut-mcp-server";

    public static async Task<string> Call(Kernel k, string action, string? tool, string? argsJson, CancellationToken c)
    {
        var cmd = Command(k);
        var parts = cmd.Split(' ', 2);
        var psi = new ProcessStartInfo(parts[0], parts.Length > 1 ? parts[1] : "")
        {
            RedirectStandardInput = true, RedirectStandardOutput = true, RedirectStandardError = true,
            UseShellExecute = false, CreateNoWindow = true,
            WorkingDirectory = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
        };
        Process proc;
        try { proc = Process.Start(psi)!; }
        catch (Exception e) when (e is System.ComponentModel.Win32Exception or InvalidOperationException)
        {
            return "NOT DONE. CapCut MCP server could not start (" + e.Message + "). It needs Node.js and the VectCutAPI backend running. Tell the owner plainly, then fall back to driving the CapCut app directly, frame by frame.";
        }
        using (proc)
        {
            var errT = proc.StandardError.ReadToEndAsync(c);
            using var limit = CancellationTokenSource.CreateLinkedTokenSource(c);
            limit.CancelAfter(TimeSpan.FromSeconds(180));
            try
            {
                async Task<JsonElement> Rpc(int id, string method, object? pars)
                {
                    var line = JsonSerializer.Serialize(new { jsonrpc = "2.0", id, method, @params = pars });
                    await proc.StandardInput.WriteLineAsync(line.AsMemory(), limit.Token);
                    await proc.StandardInput.FlushAsync(limit.Token);
                    while (true)
                    {
                        var got = await proc.StandardOutput.ReadLineAsync(limit.Token)
                            ?? throw new InvalidOperationException("CapCut MCP server closed the connection.");
                        if (got.Trim().Length == 0) continue;
                        var doc = JsonDocument.Parse(got).RootElement;
                        if (doc.TryGetProperty("id", out var rid) && rid.ValueKind == JsonValueKind.Number && rid.GetInt32() == id) return doc.Clone();
                    }
                }
                await Rpc(1, "initialize", new { protocolVersion = "2024-11-05", capabilities = new { }, clientInfo = new { name = "ONE EYE GOD", version = "1.0.0" } });
                await proc.StandardInput.WriteLineAsync(JsonSerializer.Serialize(new { jsonrpc = "2.0", method = "notifications/initialized" }).AsMemory(), limit.Token);
                if (action == "list")
                {
                    var r = await Rpc(2, "tools/list", new { });
                    var names = new List<string>();
                    if (r.TryGetProperty("result", out var res) && res.TryGetProperty("tools", out var tools))
                        foreach (var t in tools.EnumerateArray()) names.Add(t.GetProperty("name").GetString() + " - " + (t.TryGetProperty("description", out var d) ? d.GetString() : ""));
                    return names.Count == 0 ? "CapCut MCP server answered but listed no tools." :
                        "[CapCut MCP tools. Build the draft with these, then open it in the CapCut app, preview, fix, export.]\n" + string.Join("\n", names);
                }
                JsonNode? args = null;
                if (!string.IsNullOrWhiteSpace(argsJson)) args = JsonNode.Parse(argsJson);
                var call = await Rpc(2, "tools/call", new { name = tool, arguments = args });
                if (call.TryGetProperty("error", out var error))
                    return "NOT DONE. CapCut MCP error: " + error.ToString() + " Tell the owner plainly and fall back to driving CapCut directly if it cannot be fixed.";
                var text = new StringBuilder();
                if (call.TryGetProperty("result", out var result) && result.TryGetProperty("content", out var content))
                    foreach (var item in content.EnumerateArray())
                        if (item.TryGetProperty("text", out var t)) text.AppendLine(t.GetString());
                var said = text.ToString().Trim();
                return (said.Length > 0 ? said : "CapCut MCP call finished with no message.") +
                    "\nNext: when the draft is saved, open CapCut, open this draft, watch the preview, fix clean, then export. Never claim the edit is done until the preview or exported file shows it.";
            }
            catch (OperationCanceledException)
            {
                try { proc.Kill(true); } catch (InvalidOperationException) { }
                return "NOT DONE. CapCut MCP did not answer in 3 minutes and was stopped. Tell the owner plainly, then drive the CapCut app directly instead.";
            }
            catch (Exception e) when (e is InvalidOperationException or JsonException or IOException)
            {
                var err = "";
                try { err = await errT.WaitAsync(TimeSpan.FromSeconds(2), c); } catch { }
                return "NOT DONE. CapCut MCP failed: " + e.Message + (err.Length > 0 ? " " + err[..Math.Min(400, err.Length)] : "") +
                    " Tell the owner plainly (Node.js + VectCutAPI backend may not be running), then fall back to driving the CapCut app directly, frame by frame.";
            }
            finally { try { if (!proc.HasExited) proc.Kill(true); } catch (InvalidOperationException) { } }
        }
    }
}
