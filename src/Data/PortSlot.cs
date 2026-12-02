
namespace Orchestrator.Data;

public sealed class PortSlot
{
    
    public readonly ushort Port;
    public bool IsFree {get; private set;}
    private readonly object _locker;

    public PortSlot(ushort port)
    {
        Port = port;
        IsFree = true;

        _locker = new();
    }

    public void TakePort()
    {
        lock(_locker)
        {
            IsFree = false;
        }
    }
    public void ReleasePort()
    {
        lock(_locker)
        {
            IsFree = true;
        }
    }


}