
using Orchestrator.Data;

namespace Orchestrator.Managers;

public sealed class ProfileManager
{
    
    private readonly LaunchProfile _serverProfile;

    public ProfileManager()
    {
        
        _serverProfile = new LaunchProfile(
            ExecutablePath: Environment.GetEnvironmentVariable("EXEC_PATH") ?? "/app/room_server_linux/run.sh",
            Arguments: ["--PORT", "{port}"],
            Env: new Dictionary<string, string>(),
            WorkingDirectory: Environment.GetEnvironmentVariable("WORK_DIR") ?? "/app/room_server_linux",
            SoftStopTimeoutMs: 5000
        );

    }

    public bool TryGetProfile(out LaunchProfile profile)
    {
        
        profile = _serverProfile;
        return true;

    }

}