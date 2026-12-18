namespace PeakMediaMcpServer.Tests.SoloNarration;

/// <summary>
/// A fact that needs the server's home directory to be a temp directory. On Windows the server finds home
/// through the user profile, which a child process cannot redirect (it ignores <c>HOME</c> and
/// <c>USERPROFILE</c>), so the runner reports the fact as Skipped there; it runs on macOS and Linux.
/// </summary>
public sealed class NotOnWindowsFactAttribute : FactAttribute
{
    public NotOnWindowsFactAttribute()
    {
        if (OperatingSystem.IsWindows())
        {
            Skip = "Needs a redirected home directory, which Windows does not allow — runs on macOS and Linux";
        }
    }
}
