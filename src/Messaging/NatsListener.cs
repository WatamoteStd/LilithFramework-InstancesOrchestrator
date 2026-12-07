using NATS.Client.Core;
using NATS.Client.Serializers.Json;
using NATS.Net;
using Orchestrator.Contracts;
using Orchestrator.Messages;
using SharedContract.OrchestratorData;

namespace Orchestrator.Messaging;

public sealed class NatsListener
{
    private readonly NatsClient _nats;
    private readonly IInstanceManager _instanceManager;

    public NatsListener(IInstanceManager manager)
    {
        _instanceManager = manager;

        var opts = NatsOpts.Default with
        {
            Url = Environment.GetEnvironmentVariable("NATS_URL") ?? "nats://localhost:4222",
            SerializerRegistry = NatsJsonSerializerRegistry.Default
        };
        _nats = new NatsClient(opts);

    }

    public async Task RunAsync(CancellationToken ct)
    {
        
        try
        {
            await Task.WhenAll(
                ListenCreatedAsync(ct),
                ListenStoppedAsync(ct)
            );
        }
        catch(OperationCanceledException) when (ct.IsCancellationRequested)
        {
            
        }

    }

    private async Task ListenCreatedAsync(CancellationToken ct)
    {
        
        await foreach (var msg in _nats.SubscribeAsync<MatchCreateInfo>("matchmaking.created", cancellationToken:ct))
        {
            
            try
            {
                var match = msg.Data;
                if(match.MatchId == Guid.Empty)
                {
                    Console.WriteLine("[NatsListener] : matchmaking.created >>> Invalid message.");
                    continue;
                }

                bool started = _instanceManager.TryExecuteInstance(match.MatchId, out ushort port);
                Console.WriteLine($"[NatsListener] : matchmaking.created >>> match={match.MatchId} started={started} port={port}");


                if(started)
                {
                    var ready = match with { Port = port, ServerIp = GlobalInfo.OrchstratorIp };
                    await PushServerStartedAsync(ready);
                }
                

            }
            catch (Exception ex)
            {
                Console.WriteLine($"[NatsListener] : Error: {ex.Message}");
            }

        }

    }

    private async Task ListenStoppedAsync(CancellationToken ct)
    {
        
        await foreach(var msg in _nats.SubscribeAsync<MatchStopped>("matchmaking.stopped", cancellationToken:ct))
        {
            
            try
            {
                var match = msg.Data;
                if(match is null || match.MatchId == Guid.Empty) 
                {
                    Console.WriteLine("[NatsListener] : matchmaking.stopped >>> Invalid message.");
                    continue;
                }

                bool stopped = await _instanceManager.StopInstanceAsync(
                    match.MatchId,
                    match.Mode
                );
                Console.WriteLine($"[NatsListener] : matchmaking.stopped >>> match={match.MatchId} mode={match.Mode} stopped={stopped}");

            }
            catch (Exception ex)
            {
                Console.WriteLine($"[NatsListener] : matchmaking.stopped error: {ex.Message}");

            }

        }

    }

    private async Task PushServerStartedAsync(MatchCreateInfo match)
    {
        
        await _nats.PublishAsync(subject: "orchestrator.match.ready", data: match, serializer: NatsJsonSerializer<MatchCreateInfo>.Default);
        

    }

}