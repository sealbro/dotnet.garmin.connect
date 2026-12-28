using System;
using System.Text.Json.Serialization;

namespace Garmin.Connect.Models;

/// <summary>Floors climbed through a day, in 15-minute intervals.</summary>
public record GarminFloorsData
{
    [JsonPropertyName("startTimestampGMT")]
    public DateTime? StartTimestampGmt { get; init; }

    [JsonPropertyName("endTimestampGMT")]
    public DateTime? EndTimestampGmt { get; init; }

    [JsonPropertyName("startTimestampLocal")]
    public DateTime? StartTimestampLocal { get; init; }

    [JsonPropertyName("endTimestampLocal")]
    public DateTime? EndTimestampLocal { get; init; }

    [JsonPropertyName("floorsValueDescriptorDTOList")]
    public GarminStressValueDescriptor[] FloorsValueDescriptorDtoList { get; init; }

    /// <summary>
    /// Heterogeneous tuples: [startTimeGMT, endTimeGMT, floorsAscended, floorsDescended].
    /// Null on a day without floor data.
    /// </summary>
    [JsonPropertyName("floorValuesArray")]
    public object[][] FloorValuesArray { get; init; }
}