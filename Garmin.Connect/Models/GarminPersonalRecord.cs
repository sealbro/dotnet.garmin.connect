using System;
using System.Text.Json.Serialization;

namespace Garmin.Connect.Models;

public record GarminPersonalRecord
{
    [JsonPropertyName("id")]
    public long Id { get; init; }

    [JsonPropertyName("typeId")]
    public long TypeId { get; init; }

    /// <summary><c>ACCEPTED</c> for a record, <c>CANDIDATE</c> for one waiting to be accepted.</summary>
    [JsonPropertyName("status")]
    public string Status { get; init; }

    [JsonPropertyName("activityId")]
    public long ActivityId { get; init; }

    [JsonPropertyName("activityName")]
    public string ActivityName { get; init; }

    [JsonPropertyName("activityType")]
    public string ActivityType { get; init; }

    [JsonPropertyName("activityStartDateTimeInGMT")]
    public long ActivityStartDateTimeInGmt { get; init; }

    [JsonPropertyName("actStartDateTimeInGMTFormatted")]
    public DateTime? ActStartDateTimeInGmtFormatted { get; init; }

    [JsonPropertyName("activityStartDateTimeLocal")]
    public long? ActivityStartDateTimeLocal { get; init; }

    [JsonPropertyName("activityStartDateTimeLocalFormatted")]
    public DateTime? ActivityStartDateTimeLocalFormatted { get; init; }

    [JsonPropertyName("value")]
    public double Value { get; init; }

    [JsonPropertyName("prStartTimeGmt")]
    public long PrStartTimeGmt { get; init; }

    [JsonPropertyName("prStartTimeGmtFormatted")]
    public DateTime PrStartTimeGmtFormatted { get; init; }

    [JsonPropertyName("prStartTimeLocal")]
    public long PrStartTimeLocal { get; init; }

    [JsonPropertyName("prStartTimeLocalFormatted")]
    public DateTime? PrStartTimeLocalFormatted { get; init; }

    [JsonPropertyName("prTypeLabelKey")]
    public string PrTypeLabelKey { get; init; }

    [JsonPropertyName("poolLengthUnit")]
    public PoolLengthUnit PoolLengthUnit { get; init; }
}

public record PoolLengthUnit
{
    [JsonPropertyName("id")]
    public long Id { get; init; }

    [JsonPropertyName("key")]
    public string Key { get; init; }

    [JsonPropertyName("factor")]
    public double Factor { get; init; }
}

/// <summary>A kind of personal record, such as the fastest 1 km run.</summary>
public record GarminPersonalRecordType
{
    [JsonPropertyName("id")]
    public long Id { get; init; }

    /// <summary>Translation key, such as <c>pr.label.1k.run</c>.</summary>
    [JsonPropertyName("key")]
    public string Key { get; init; }

    [JsonPropertyName("visible")]
    public bool Visible { get; init; }

    [JsonPropertyName("sport")]
    public string Sport { get; init; }

    [JsonPropertyName("minValue")]
    public double? MinValue { get; init; }

    [JsonPropertyName("maxValue")]
    public double? MaxValue { get; init; }
}