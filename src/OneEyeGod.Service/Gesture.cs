using System.Diagnostics;

namespace OneEyeGod.Service;

/// <summary>Webcam and Iron Man style hand control. The engine is gesture/gesture.py beside the
/// program: MediaPipe hand landmarks, pinch = click, hold pinch = drag, thumb+middle = right
/// click, two fingers = scroll, fist = pause. It runs only when the owner turns it on, shows a
/// camera preview the whole time, and stops the moment they say so. Python and its packages are
/// fetched once, on first use, never inside the setup.</summary>
public sealed class Gesture
{
    Process? _proc;
    public bool On => _proc is { HasExited: false };

    static string? Script()
    {
        for (var d = new DirectoryInfo(AppContext.BaseDirectory); d != null; d = d.Parent)
        {
            var p = Path.Combine(d.FullName, "gesture", "gesture.py");
            if (File.Exists(p)) return p;
        }
        return null;
    }

    static string? Python()
    {
        foreach (var name in new[] { "python", "py", "python3" })
        {
            try
            {
                using var p = Process.Start(new ProcessStartInfo(name, "--version") { UseShellExecute = false, CreateNoWindow = true, RedirectStandardOutput = true, RedirectStandardError = true });
                if (p != null && p.WaitForExit(4000) && p.ExitCode == 0) return name;
            }
            catch (System.ComponentModel.Win32Exception) { }
        }
        return null;
    }

    static async Task<string> Run(string exe, string args, int seconds, CancellationToken c)
    {
        using var p = Process.Start(new ProcessStartInfo(exe, args) { UseShellExecute = false, CreateNoWindow = true, RedirectStandardOutput = true, RedirectStandardError = true })!;
        var outT = p.StandardOutput.ReadToEndAsync(c); var errT = p.StandardError.ReadToEndAsync(c);
        using var limit = CancellationTokenSource.CreateLinkedTokenSource(c); limit.CancelAfter(TimeSpan.FromSeconds(seconds));
        try { await p.WaitForExitAsync(limit.Token); }
        catch (OperationCanceledException) { try { p.Kill(true); } catch (InvalidOperationException) { } return "TIMEOUT"; }
        return (await outT) + await errT;
    }

    /// <summary>First use only: MediaPipe and OpenCV into the owner's Python, and the hand model.</summary>
    async Task<string?> Ready(CancellationToken c)
    {
        if (Script() == null) return "The gesture engine is not next to this copy of ONE EYE GOD.";
        if (Python() is not { } py) return "Hand control needs Python on this PC and it is not installed. Tell the owner: Python chahiye, python.org se install karna hoga, phir main haath ke ishaare se control chala sakta hoon.";
        var check = await Run(py, "-c \"import mediapipe, cv2; print('OK')\"", 30, c);
        if (!check.Contains("OK"))
        {
            var pip = await Run(py, "-m pip install --user --quiet mediapipe opencv-python", 600, c);
            check = await Run(py, "-c \"import mediapipe, cv2; print('OK')\"", 30, c);
            if (!check.Contains("OK")) return "I could not set up hand control on this PC. " + (pip.Length > 300 ? pip[^300..] : pip);
        }
        return null;
    }

    static string CameraWhy() { Admin.OpenWindowsSettings("privacy-webcam"); return "NOT DONE. The webcam did not open. One of three reasons: no camera on this PC, another app is using it, or Windows camera privacy is off. I opened Settings, Privacy, Camera: turn on camera access and allow desktop apps, close any app using the camera, then ask me again."; }

    public async Task<string> Start(CancellationToken c)
    {
        if (On) return "Hand control is already on. The camera preview shows your hand: index finger moves the cursor, pinch clicks, hold pinch drags, thumb+middle right-clicks, two fingers scroll, fist pauses.";
        if (await Ready(c) is { } why) return "NOT DONE. " + why;
        var py = Python()!;
        _proc = Process.Start(new ProcessStartInfo(py, $"\"{Script()}\" run") { UseShellExecute = false, CreateNoWindow = true, RedirectStandardOutput = true, RedirectStandardError = true });
        await Task.Delay(2500, c);
        if (_proc == null || _proc.HasExited)
        {
            var err = _proc == null ? "" : await _proc.StandardError.ReadToEndAsync(c);
            _proc = null;
            return err.Contains("NO_CAMERA")
                ? CameraWhy()
                : "NOT DONE. Hand control could not start. " + (err.Length > 300 ? err[^300..] : err);
        }
        return "Hand control on, Iron Man style. Camera preview is on screen the whole time. Index finger: cursor. Thumb+index pinch: click, hold: drag. Thumb+middle pinch: right click. Two fingers up: scroll by moving the hand. Fist: pause. Say 'hand control band karo' to stop.";
    }

    public string Stop()
    {
        if (!On) { _proc = null; return "Hand control is already off. The webcam is not being used."; }
        try { _proc!.Kill(true); } catch (InvalidOperationException) { }
        _proc = null;
        return "Hand control off. Webcam band, camera is not being used any more.";
    }

    /// <summary>One webcam picture, only when the owner asks. Returns the file, or why not.</summary>
    public async Task<(string? File, string Why)> Snapshot(CancellationToken c)
    {
        if (await Ready(c) is { } why) return (null, why);
        var file = Path.Combine(Path.GetTempPath(), "one-eye-god-cam-" + Guid.NewGuid().ToString("n") + ".jpg");
        var r = await Run(Python()!, $"\"{Script()}\" snapshot \"{file}\"", 30, c);
        if (r.Contains("NO_CAMERA") || r.Contains("NO_FRAME")) return (null, CameraWhy());
        return File.Exists(file) ? (file, "") : (null, "The webcam picture could not be taken. " + (r.Length > 200 ? r[^200..] : r));
    }
}
