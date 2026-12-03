using Orchestrator.Data;
namespace Orchestrator.Contracts;

public interface IPortManager
{
    
    bool TryGetPort(out PortSlot? port);  
    void ReturnPort(ushort portNum);

}