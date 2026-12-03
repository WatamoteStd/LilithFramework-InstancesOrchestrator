
using System.Text.Json.Serialization;
using Orchestrator.Data.Instances;
namespace Orchestrator.Messages;

public sealed class MatchStopped
{
    
    [JsonPropertyName("matchId")] public Guid MatchId {get; set;}

    [JsonConverter(typeof(JsonStringEnumConverter))]
    [JsonPropertyName("stopMode")] public StopMode Mode {get; set;}

}