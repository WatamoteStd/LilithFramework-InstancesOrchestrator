
using Orchestrator.Data.Instances;
namespace Orchestrator.Contracts;

public interface IInstanceManager
{
    
    bool TryExecuteInstance(Guid matchId, out ushort newPort);
    Task<bool> StopInstanceAsync(Guid matchId, StopMode mode);

}