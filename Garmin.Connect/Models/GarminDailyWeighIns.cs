using System;
using System.Text.Json.Serialization;
using Garmin.Connect.Converters;

namespace Garmin.Connect.Models;

public record GarminDailyWeighIns
{
    [JsonPropertyName("startDate")]
    [JsonConverter(typeof(DateOnlyConverter))]
    public DateOnly StartDate { get; init; }

    [JsonPropertyName("endDate")]
    [JsonConverter(typeof(DateOnlyConverter))]
    public DateOnly EndDate { get; init; }

    /// <summary>Every weigh-in of the day. Weights are in grams.</summary>
    [JsonPropertyName("dateWeightList")]
    public GarminWeightMeasurement[] DateWeightList { get; init; }

    [JsonPropertyName("totalAverage")]
    public GarminWeightTotalAverage TotalAverage { get; init; }
}