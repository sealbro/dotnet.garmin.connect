using System.Text.Json.Serialization;

namespace Garmin.Connect.Models;

public record GarminGearStats
{
    [JsonPropertyName("gearPk")]
    public long GearPk { get; init; }

    [JsonPropertyName("uuid")]
    public string Uuid { get; init; }

    /// <summary>Unix time in milliseconds.</summary>
    [JsonPropertyName("createDate")]
    public long CreateDate { get; init; }

    /// <summary>Unix time in milliseconds.</summary>
    [JsonPropertyName("updateDate")]
    public long UpdateDate { get; init; }

    /// <summary>In meters.</summary>
    [JsonPropertyName("totalDistance")]
    public double TotalDistance { get; init; }

    [JsonPropertyName("totalActivities")]
    public int TotalActivities { get; init; }

    [JsonPropertyName("processing")]
    public bool Processing { get; init; }
}