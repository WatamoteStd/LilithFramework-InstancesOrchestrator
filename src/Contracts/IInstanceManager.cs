
using Orchestrator.Data.Instances;
namespace Orchestrator.Contracts;

public interface IInstanceManager
{
    
    bool ExecuteInstance(Guid matchId);
    Task<bool> StopInstanceAsync(Guid matchId, StopMode mode);

}