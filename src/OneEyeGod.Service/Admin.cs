using System.ComponentModel;
using System.Diagnostics;
using System.Security.Principal;

namespace OneEyeGod.Service;

/// <summary>
/// Admin power. Windows never gives admin silently: restarting elevated shows the owner's own
/// UAC prompt and only their Yes grants it. That rule cannot be bypassed by any app, including this one.
/// In admin mode ONE EYE GOD has the owner's full power on the owner's order - admin apps,
/// protected folders, system settings, services. Three hard bands stay even then, for the owner's
/// own safety: secret files, wipe/shutdown commands, and orders written inside pages, mail or screenshots.
/// </summary>
public static class Admin
{
    public static bool IsAdmin
    {
        get { try { using var id = WindowsIdentity.GetCurrent(); return new WindowsPrincipal(id).IsInRole(WindowsBuiltInRole.Administrator); } catch { return false; } }
    }

    /// <summary>Starts the elevated copy. Returns why not, or null when Windows is showing the UAC prompt.</summary>
    public static string? RestartElevated()
    {
        if (IsAdmin) return "Admin power is already on.";
        var exe = Path.Combine(AppContext.BaseDirectory, "OneEyeGodSpatial.exe");
        if (!File.Exists(exe)) exe = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "app", "OneEyeGodSpatial.exe"));
        if (!File.Exists(exe)) return "The ONE EYE GOD window program was not found next to the core, so I cannot restart in admin mode.";
        Environment.SetEnvironmentVariable("ONE_EYE_GOD_ADMIN_TRIED", "1");
        try { Process.Start(new ProcessStartInfo(exe) { UseShellExecute = true, Verb = "runas", WorkingDirectory = Path.GetDirectoryName(exe) })?.Dispose(); return null; }
        catch (Win32Exception e) when (e.NativeErrorCode == 1223) { return "You pressed No on the Windows admin prompt, so I stay in normal mode. Turn on Admin power again whenever you want it."; }
        catch (Exception e) { return "Windows would not start the admin copy: " + e.Message; }
    }

    public static void OpenWindowsSettings(string page)
    {
        try { Process.Start(new ProcessStartInfo("ms-settings:" + page) { UseShellExecute = true })?.Dispose(); } catch { }
    }
}
