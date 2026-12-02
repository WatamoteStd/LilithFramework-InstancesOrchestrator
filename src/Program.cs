
using Orchestrator.Data;
using Orchestrator.Managers;

PortController portController = new PortController(20, 28885);
ProfileManager profileManager = new ProfileManager();

profileManager.TryGetProfile(out LaunchProfile profile);

InstanceManager instanceManager = new InstanceManager(profile, portController);

Guid guid = Guid.NewGuid();
Console.WriteLine($"[Main] Guid:{guid}");

if(instanceManager.ExecuteInstance(guid))
{
    Console.WriteLine($"[Main] Instance started succesfully!");
}
else
{
    Console.WriteLine($"[Main] Instance execute failed.");
}

Console.ReadKey();