
using System.Text.Json.Serialization;

namespace Orchestrator.Messages;

public sealed class MatchCreated
{
    [JsonPropertyName("matchId")] public Guid MatchId {get; set;}

}