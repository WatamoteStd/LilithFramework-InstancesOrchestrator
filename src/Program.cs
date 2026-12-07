
using Orchestrator;
using Orchestrator.Data;
using Orchestrator.Managers;
using Orchestrator.Messaging;

string? serverIp = Environment.GetEnvironmentVariable("SERVER_IP");
GlobalInfo.OrchstratorIp = serverIp ??= "127.0.0.1";

PortController portController = new PortController(20, 28885);
ProfileManager profileManager = new ProfileManager();

profileManager.TryGetProfile(out LaunchProfile profile);
InstanceManager instanceManager = new InstanceManager(profile, portController);

NatsListener listener = new NatsListener(instanceManager);

using var cts = new CancellationTokenSource();

Console.CancelKeyPress += (_, e) =>
{
    e.Cancel = true;
    cts.Cancel();
};

await listener.RunAsync(cts.Token);