using System.Text.Json.Serialization;

namespace Garmin.Connect.Models;

public record GarminActivitiesCount
{
    [JsonPropertyName("totalCount")]
    public int TotalCount { get; init; }

    [JsonPropertyName("multisportParentCount")]
    public int MultisportParentCount { get; init; }

    [JsonPropertyName("multisportChildCount")]
    public int MultisportChildCount { get; init; }

    [JsonPropertyName("nonMultisportCount")]
    public int NonMultisportCount { get; init; }
}