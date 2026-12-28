using System;
using System.Text.Json.Serialization;

namespace Garmin.Connect.Models;

/// <summary>Splits by kind, such as the run and walk parts of a run.</summary>
public record GarminActivityTypedSplits
{
    [JsonPropertyName("activityId")]
    public long ActivityId { get; init; }

    [JsonPropertyName("activityUUID")]
    public GarminActivityUuid ActivityUuid { get; init; }

    [JsonPropertyName("splits")]
    public GarminTypedSplit[] Splits { get; init; }
}

public record GarminTypedSplit
{
    /// <summary>Such as <c>RWD_RUN</c> or <c>RWD_WALK</c>.</summary>
    [JsonPropertyName("type")]
    public string Type { get; init; }

    [JsonPropertyName("messageIndex")]
    public int MessageIndex { get; init; }

    [JsonPropertyName("startTimeLocal")]
    public DateTime? StartTimeLocal { get; init; }

    [JsonPropertyName("startTimeGMT")]
    public DateTime? StartTimeGmt { get; init; }

    [JsonPropertyName("endTimeGMT")]
    public DateTime? EndTimeGmt { get; init; }

    [JsonPropertyName("startLatitude")]
    public double? StartLatitude { get; init; }

    [JsonPropertyName("startLongitude")]
    public double? StartLongitude { get; init; }

    [JsonPropertyName("endLatitude")]
    public double? EndLatitude { get; init; }

    [JsonPropertyName("endLongitude")]
    public double? EndLongitude { get; init; }

    [JsonPropertyName("distance")]
    public double? Distance { get; init; }

    [JsonPropertyName("duration")]
    public double? Duration { get; init; }

    [JsonPropertyName("movingDuration")]
    public double? MovingDuration { get; init; }

    [JsonPropertyName("elapsedDuration")]
    public double? ElapsedDuration { get; init; }

    [JsonPropertyName("elevationGain")]
    public double? ElevationGain { get; init; }

    [JsonPropertyName("elevationLoss")]
    public double? ElevationLoss { get; init; }

    [JsonPropertyName("startElevation")]
    public double? StartElevation { get; init; }

    [JsonPropertyName("averageSpeed")]
    public double? AverageSpeed { get; init; }

    [JsonPropertyName("averageMovingSpeed")]
    public double? AverageMovingSpeed { get; init; }

    [JsonPropertyName("maxSpeed")]
    public double? MaxSpeed { get; init; }

    [JsonPropertyName("avgVerticalSpeed")]
    public double? AvgVerticalSpeed { get; init; }

    [JsonPropertyName("avgElapsedDurationVerticalSpeed")]
    public double? AvgElapsedDurationVerticalSpeed { get; init; }

    [JsonPropertyName("calories")]
    public double? Calories { get; init; }

    [JsonPropertyName("bmrCalories")]
    public double? BmrCalories { get; init; }

    [JsonPropertyName("averageHR")]
    public double? AverageHr { get; init; }

    [JsonPropertyName("maxHR")]
    public double? MaxHr { get; init; }

    [JsonPropertyName("averageRunCadence")]
    public double? AverageRunCadence { get; init; }

    [JsonPropertyName("maxRunCadence")]
    public double? MaxRunCadence { get; init; }

    [JsonPropertyName("averageTemperature")]
    public double? AverageTemperature { get; init; }

    [JsonPropertyName("maxTemperature")]
    public double? MaxTemperature { get; init; }

    [JsonPropertyName("minTemperature")]
    public double? MinTemperature { get; init; }

    [JsonPropertyName("strideLength")]
    public double? StrideLength { get; init; }

    [JsonPropertyName("avgStepLength")]
    public double? AvgStepLength { get; init; }

    [JsonPropertyName("groundContactTime")]
    public double? GroundContactTime { get; init; }

    [JsonPropertyName("groundContactBalanceLeft")]
    public double? GroundContactBalanceLeft { get; init; }

    [JsonPropertyName("verticalOscillation")]
    public double? VerticalOscillation { get; init; }

    [JsonPropertyName("verticalRatio")]
    public double? VerticalRatio { get; init; }

    [JsonPropertyName("totalExerciseReps")]
    public int? TotalExerciseReps { get; init; }
}