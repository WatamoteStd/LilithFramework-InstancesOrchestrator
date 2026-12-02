
using System.Diagnostics;
namespace Orchestrator.Data;

public class PortSlot
{
    
    public readonly ushort Port;
    public bool IsFree {get; set;}
    public int ProcessId {get; private set;}

    public PortSlot(ushort port)
    {
        Port = port;
        IsFree = true;
        ProcessId = -1;
    }

    public void TakePort(int processId)
    {
        ProcessId = processId;
        IsFree = false;
    }
    public void ReleasePort()
    {
        IsFree = true;
        ProcessId = -1;
    }


}