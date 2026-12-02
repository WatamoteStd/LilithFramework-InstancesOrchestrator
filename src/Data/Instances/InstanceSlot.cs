
using System.Diagnostics;

namespace Orchestrator.Data.Instances;

public sealed class InstanceSlot
{
    public Guid MatchId {get; private set;}
    public ushort Port {get; private set;}
    public InstanceState State {get; private set;}
    public LaunchProfile Profile {get; private set;}
    public Process PlatformProcess {get; private set;}
    public DateTime StartedAt {get; private set;} = DateTime.UtcNow;

    public InstanceSlot(Guid matchId, ushort port, LaunchProfile profile, Process process)
    {
        MatchId = matchId;
        Port = port;
        Profile = profile;
        PlatformProcess = process;
        State = InstanceState.Starting;
    }

    public void ChangeState(InstanceState state)
    {
        State = state;
    }

}