using NATS.Net;
using Orchestrator.Contracts;
using Orchestrator.Messages;

namespace Orchestrator.Messaging;

public sealed class NatsListener
{
    private readonly NatsClient _nats = new();
    private readonly IInstanceManager _instanceManager;

    public NatsListener(IInstanceManager manager)
    {
        _instanceManager = manager;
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
        
        await foreach (var msg in _nats.SubscribeAsync<MatchCreated>("matchmaking.created", cancellationToken:ct))
        {
            
            try
            {
                var match = msg.Data;
                if(match is null || match.MatchId == Guid.Empty)
                {
                    Console.WriteLine("[NatsListener] : matchmaking.created >>> Invalid message.");
                    continue;
                }

                bool started = _instanceManager.ExecuteInstance(match.MatchId);
                Console.WriteLine($"[NatsListener] : matchmaking.created >>> match={match.MatchId} started={started}");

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

}