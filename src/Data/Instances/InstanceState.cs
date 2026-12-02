
namespace Orchestrator.Data.Instances;

public enum InstanceState : byte
{
    
    Starting = 0,
    Running = 1,
    Stopping = 2,
    Stopped = 3,
    Failed = 4

}