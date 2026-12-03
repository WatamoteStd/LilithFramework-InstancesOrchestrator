
namespace Orchestrator.Data;

public record struct LaunchProfile(
    string ExecutablePath,
    string[] Arguments,
    Dictionary<string, string> Env,
    string WorkingDirectory,
    int SoftStopTimeoutMs
);