using System.Collections.Concurrent;
using Orchestrator.Contracts;
using Orchestrator.Data;

namespace Orchestrator.Managers;

public class PortController : IPortManager
{
    
    private readonly ConcurrentDictionary<ushort, PortSlot> _ports = new();
    private readonly ConcurrentQueue<PortSlot> _freePorts = new();

    public PortController(ushort portCount, ushort startPort)
    {
        
        for(ushort i = startPort; i < startPort + portCount; i++)
        {
            PortSlot slot = new PortSlot(i);
            _ports.TryAdd(i, slot);
            _freePorts.Enqueue(slot);
        }

    }

    public bool TryGetPort(out PortSlot? port)
    {
        if(_freePorts.TryDequeue(out port))
        {
            port.TakePort();
            return true;
        }

        port = null;
        return false;
    }

    public void ReturnPort(ushort portNum)
    {
        if(_ports.TryGetValue(portNum, out var slot))
        {
            if(!slot.IsFree)
            {
                slot.ReleasePort();
                _freePorts.Enqueue(slot);
            }
        }
    }

}