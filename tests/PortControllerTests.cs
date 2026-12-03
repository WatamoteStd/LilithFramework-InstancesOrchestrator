using Orchestrator.Data;
using Orchestrator.Managers;

namespace Orchestrator.Tests;

public sealed class PortControllerTests
{
    [Fact]
    public void TryGetPort_WhenPortIsAvalible_ReturnPort()
    {
        
        var controller = new PortController(1, 28885);

        bool result = controller.TryGetPort(out var port);

        Assert.NotNull(port);
        Assert.True(result);
        Assert.Equal(28885, port!.Port);
        Assert.False(port.IsFree);

    }

    [Fact]
    public void TryGetPort_WhenAllPortsAreTaken_ReturnFalse()
    {
        
        var controller = new PortController(1, 28885);

        bool result1 = controller.TryGetPort(out var first);
        bool result2 = controller.TryGetPort(out var sec);

        Assert.NotNull(first);
        Assert.True(result1);

        Assert.False(result2);
        Assert.Null(sec);

    }

    [Fact]
    public void TakeAndReturn_ReturnSamePort()
    {
        
        var controller = new PortController(1, 28885);

        bool result1 = controller.TryGetPort(out var port);

        Assert.True(result1);
        Assert.NotNull(port);

        controller.ReturnPort(port!.Port);

        bool result2 = controller.TryGetPort(out var samePort);

        Assert.True(result2);
        Assert.NotNull(samePort);
        Assert.Equal(port!.Port, samePort.Port);


    }

    [Fact]
    public void TakePort_ReturnTwice_RetunrsSingle()
    {
        
        var controller = new PortController(1, 28885);

        bool result = controller.TryGetPort(out var orig);
        Assert.True(result);
        Assert.NotNull(orig);

        controller.ReturnPort(orig.Port);
        controller.ReturnPort(orig.Port);

        Assert.True(orig.IsFree);

        bool takeRes1 = controller.TryGetPort(out var port);
        bool takeRes2 = controller.TryGetPort(out var port2);

        Assert.True(takeRes1);
        Assert.NotNull(port);
        Assert.False(takeRes2);
        Assert.Null(port2);
        Assert.Equal(orig.Port, port.Port);
        Assert.False(port.IsFree);

    }

    [Fact]
    public void TakeAllPorts10Times_Return10Times_AllFreeAndValid()
    {
        
        var controller = new PortController(10, 28885);
        var list = new List<PortSlot>();
        var hash = new HashSet<ushort>();
        int count = 10;

        while(count > 0)
        {
            
            for(int i = 0; i < 10; i++)
            {
            
                bool res = controller.TryGetPort(out var port);
                Assert.True(res);
                Assert.NotNull(port);
                Assert.False(port.IsFree);

                list.Add(port);
                hash.Add(port.Port);

            }

            Assert.Equal(10, hash.Count);
            Assert.False(controller.TryGetPort(out _));

            foreach(var port in list)
            {
                controller.ReturnPort(port.Port);
                Assert.True(port.IsFree);
            }

            list.Clear();
            hash.Clear();

            count--;

        }


    }

}
