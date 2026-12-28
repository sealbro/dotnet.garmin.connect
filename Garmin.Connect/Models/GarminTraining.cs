using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Garmin.Connect.Converters;

namespace Garmin.Connect.Models;

/// <summary>One training readiness snapshot. Garmin sends one per wake-up or update, the latest has the newest timestamp.</summary>
public record GarminTrainingReadiness
{
    [JsonPropertyName("userProfilePK")]
    public long UserProfilePk { get; init; }

    [JsonPropertyName("calendarDate")]
    [JsonConverter(typeof(DateOnlyConverter))]
    public DateOnly CalendarDate { get; init; }

    [JsonPropertyName("timestamp")]
    public DateTime? Timestamp { get; init; }

    [JsonPropertyName("timestampLocal")]
    public DateTime? TimestampLocal { get; init; }

    [JsonPropertyName("deviceId")]
    public long? DeviceId { get; init; }

    [JsonPropertyName("score")]
    public int? Score { get; init; }

    [JsonPropertyName("level")]
    public string Level { get; init; }

    [JsonPropertyName("feedbackLong")]
    public string FeedbackLong { get; init; }

    [JsonPropertyName("feedbackShort")]
    public string FeedbackShort { get; init; }

    [JsonPropertyName("sleepScore")]
    public int? SleepScore { get; init; }

    [JsonPropertyName("sleepScoreFactorPercent")]
    public int? SleepScoreFactorPercent { get; init; }

    [JsonPropertyName("sleepScoreFactorFeedback")]
    public string SleepScoreFactorFeedback { get; init; }

    /// <summary>In minutes.</summary>
    [JsonPropertyName("recoveryTime")]
    public int? RecoveryTime { get; init; }

    [JsonPropertyName("recoveryTimeFactorPercent")]
    public int? RecoveryTimeFactorPercent { get; init; }

    [JsonPropertyName("recoveryTimeFactorFeedback")]
    public string RecoveryTimeFactorFeedback { get; init; }

    /// <summary><c>REACHED_ZERO</c> means fully recovered, whatever <see cref="RecoveryTime"/> says.</summary>
    [JsonPropertyName("recoveryTimeChangePhrase")]
    public string RecoveryTimeChangePhrase { get; init; }

    [JsonPropertyName("acwrFactorPercent")]
    public int? AcwrFactorPercent { get; init; }

    [JsonPropertyName("acwrFactorFeedback")]
    public string AcwrFactorFeedback { get; init; }

    [JsonPropertyName("hrvFactorPercent")]
    public int? HrvFactorPercent { get; init; }

    [JsonPropertyName("hrvFactorFeedback")]
    public string HrvFactorFeedback { get; init; }

    [JsonPropertyName("stressHistoryFactorPercent")]
    public int? StressHistoryFactorPercent { get; init; }

    [JsonPropertyName("stressHistoryFactorFeedback")]
    public string StressHistoryFactorFeedback { get; init; }

    [JsonPropertyName("inputContext")]
    public string InputContext { get; init; }
}

public record GarminTrainingStatus
{
    [JsonPropertyName("userId")]
    public long UserId { get; init; }

    [JsonPropertyName("mostRecentVO2Max")]
    public GarminMaxMetrics MostRecentVo2Max { get; init; }

    [JsonPropertyName("mostRecentTrainingLoadBalance")]
    public GarminTrainingLoadBalance MostRecentTrainingLoadBalance { get; init; }

    [JsonPropertyName("mostRecentTrainingStatus")]
    public GarminTrainingStatusSummary MostRecentTrainingStatus { get; init; }
}

public record GarminTrainingLoadBalance
{
    [JsonPropertyName("userId")]
    public long UserId { get; init; }

    /// <summary>Keyed by device id.</summary>
    [JsonPropertyName("metricsTrainingLoadBalanceDTOMap")]
    public Dictionary<string, GarminDeviceTrainingLoadBalance> MetricsTrainingLoadBalanceDtoMap { get; init; }

    [JsonPropertyName("recordedDevices")]
    public GarminRecordedDevice[] RecordedDevices { get; init; }
}

public record GarminDeviceTrainingLoadBalance
{
    [JsonPropertyName("calendarDate")]
    [JsonConverter(typeof(DateOnlyConverter))]
    public DateOnly CalendarDate { get; init; }

    [JsonPropertyName("deviceId")]
    public long DeviceId { get; init; }

    [JsonPropertyName("monthlyLoadAerobicLow")]
    public double? MonthlyLoadAerobicLow { get; init; }

    [JsonPropertyName("monthlyLoadAerobicHigh")]
    public double? MonthlyLoadAerobicHigh { get; init; }

    [JsonPropertyName("monthlyLoadAnaerobic")]
    public double? MonthlyLoadAnaerobic { get; init; }

    [JsonPropertyName("monthlyLoadAerobicLowTargetMin")]
    public double? MonthlyLoadAerobicLowTargetMin { get; init; }

    [JsonPropertyName("monthlyLoadAerobicLowTargetMax")]
    public double? MonthlyLoadAerobicLowTargetMax { get; init; }

    [JsonPropertyName("monthlyLoadAerobicHighTargetMin")]
    public double? MonthlyLoadAerobicHighTargetMin { get; init; }

    [JsonPropertyName("monthlyLoadAerobicHighTargetMax")]
    public double? MonthlyLoadAerobicHighTargetMax { get; init; }

    [JsonPropertyName("monthlyLoadAnaerobicTargetMin")]
    public double? MonthlyLoadAnaerobicTargetMin { get; init; }

    [JsonPropertyName("monthlyLoadAnaerobicTargetMax")]
    public double? MonthlyLoadAnaerobicTargetMax { get; init; }

    [JsonPropertyName("trainingBalanceFeedbackPhrase")]
    public string TrainingBalanceFeedbackPhrase { get; init; }

    [JsonPropertyName("primaryTrainingDevice")]
    public bool PrimaryTrainingDevice { get; init; }
}

public record GarminTrainingStatusSummary
{
    [JsonPropertyName("userId")]
    public long UserId { get; init; }

    /// <summary>Keyed by device id.</summary>
    [JsonPropertyName("latestTrainingStatusData")]
    public Dictionary<string, GarminDeviceTrainingStatus> LatestTrainingStatusData { get; init; }

    [JsonPropertyName("recordedDevices")]
    public GarminRecordedDevice[] RecordedDevices { get; init; }

    [JsonPropertyName("showSelector")]
    public bool ShowSelector { get; init; }

    [JsonPropertyName("lastPrimarySyncDate")]
    public DateOnly? LastPrimarySyncDate { get; init; }
}

public record GarminDeviceTrainingStatus
{
    [JsonPropertyName("calendarDate")]
    [JsonConverter(typeof(DateOnlyConverter))]
    public DateOnly CalendarDate { get; init; }

    [JsonPropertyName("sinceDate")]
    public DateOnly? SinceDate { get; init; }

    [JsonPropertyName("weeklyTrainingLoad")]
    public double? WeeklyTrainingLoad { get; init; }

    [JsonPropertyName("trainingStatus")]
    public int TrainingStatus { get; init; }

    /// <summary>Unix time in milliseconds.</summary>
    [JsonPropertyName("timestamp")]
    public long Timestamp { get; init; }

    [JsonPropertyName("deviceId")]
    public long DeviceId { get; init; }

    [JsonPropertyName("loadTunnelMin")]
    public double? LoadTunnelMin { get; init; }

    [JsonPropertyName("loadTunnelMax")]
    public double? LoadTunnelMax { get; init; }

    [JsonPropertyName("loadLevelTrend")]
    public string LoadLevelTrend { get; init; }

    [JsonPropertyName("sport")]
    public string Sport { get; init; }

    [JsonPropertyName("subSport")]
    public string SubSport { get; init; }

    [JsonPropertyName("fitnessTrendSport")]
    public string FitnessTrendSport { get; init; }

    [JsonPropertyName("fitnessTrend")]
    public int FitnessTrend { get; init; }

    [JsonPropertyName("trainingStatusFeedbackPhrase")]
    public string TrainingStatusFeedbackPhrase { get; init; }

    [JsonPropertyName("trainingPaused")]
    public bool TrainingPaused { get; init; }

    [JsonPropertyName("acuteTrainingLoadDTO")]
    public GarminAcuteTrainingLoad AcuteTrainingLoadDto { get; init; }

    [JsonPropertyName("primaryTrainingDevice")]
    public bool PrimaryTrainingDevice { get; init; }
}

public record GarminAcuteTrainingLoad
{
    [JsonPropertyName("acwrPercent")]
    public int? AcwrPercent { get; init; }

    [JsonPropertyName("acwrStatus")]
    public string AcwrStatus { get; init; }

    [JsonPropertyName("acwrStatusFeedback")]
    public string AcwrStatusFeedback { get; init; }

    [JsonPropertyName("dailyTrainingLoadAcute")]
    public double? DailyTrainingLoadAcute { get; init; }

    [JsonPropertyName("maxTrainingLoadChronic")]
    public double? MaxTrainingLoadChronic { get; init; }

    [JsonPropertyName("minTrainingLoadChronic")]
    public double? MinTrainingLoadChronic { get; init; }

    [JsonPropertyName("dailyTrainingLoadChronic")]
    public double? DailyTrainingLoadChronic { get; init; }

    [JsonPropertyName("dailyAcuteChronicWorkloadRatio")]
    public double? DailyAcuteChronicWorkloadRatio { get; init; }
}

public record GarminRecordedDevice
{
    [JsonPropertyName("deviceId")]
    public long DeviceId { get; init; }

    [JsonPropertyName("deviceName")]
    public string DeviceName { get; init; }

    [JsonPropertyName("imageURL")]
    public string ImageUrl { get; init; }

    [JsonPropertyName("category")]
    public int Category { get; init; }
}

/// <summary>VO2 max and heat and altitude acclimation on one day.</summary>
public record GarminMaxMetrics
{
    [JsonPropertyName("userId")]
    public long UserId { get; init; }

    /// <summary>Running or walking VO2 max.</summary>
    [JsonPropertyName("generic")]
    public GarminVo2Max Generic { get; init; }

    [JsonPropertyName("cycling")]
    public GarminVo2Max Cycling { get; init; }

    [JsonPropertyName("heatAltitudeAcclimation")]
    public GarminHeatAltitudeAcclimation HeatAltitudeAcclimation { get; init; }
}

public record GarminVo2Max
{
    [JsonPropertyName("calendarDate")]
    [JsonConverter(typeof(DateOnlyConverter))]
    public DateOnly CalendarDate { get; init; }

    [JsonPropertyName("vo2MaxPreciseValue")]
    public double? Vo2MaxPreciseValue { get; init; }

    [JsonPropertyName("vo2MaxValue")]
    public double? Vo2MaxValue { get; init; }

    [JsonPropertyName("fitnessAge")]
    public int? FitnessAge { get; init; }

    [JsonPropertyName("fitnessAgeDescription")]
    public string FitnessAgeDescription { get; init; }

    [JsonPropertyName("maxMetCategory")]
    public int MaxMetCategory { get; init; }

    [JsonPropertyName("sport")]
    public string Sport { get; init; }

    [JsonPropertyName("subSport")]
    public string SubSport { get; init; }
}

public record GarminHeatAltitudeAcclimation
{
    [JsonPropertyName("calendarDate")]
    [JsonConverter(typeof(DateOnlyConverter))]
    public DateOnly CalendarDate { get; init; }

    [JsonPropertyName("altitudeAcclimationDate")]
    public DateOnly? AltitudeAcclimationDate { get; init; }

    [JsonPropertyName("previousAltitudeAcclimationDate")]
    public DateOnly? PreviousAltitudeAcclimationDate { get; init; }

    [JsonPropertyName("heatAcclimationDate")]
    public DateOnly? HeatAcclimationDate { get; init; }

    [JsonPropertyName("previousHeatAcclimationDate")]
    public DateOnly? PreviousHeatAcclimationDate { get; init; }

    [JsonPropertyName("altitudeAcclimation")]
    public int? AltitudeAcclimation { get; init; }

    [JsonPropertyName("previousAltitudeAcclimation")]
    public int? PreviousAltitudeAcclimation { get; init; }

    [JsonPropertyName("heatAcclimationPercentage")]
    public int? HeatAcclimationPercentage { get; init; }

    [JsonPropertyName("previousHeatAcclimationPercentage")]
    public int? PreviousHeatAcclimationPercentage { get; init; }

    [JsonPropertyName("heatTrend")]
    public string HeatTrend { get; init; }

    [JsonPropertyName("altitudeTrend")]
    public string AltitudeTrend { get; init; }

    [JsonPropertyName("currentAltitude")]
    public int? CurrentAltitude { get; init; }

    [JsonPropertyName("previousAltitude")]
    public int? PreviousAltitude { get; init; }

    [JsonPropertyName("acclimationPercentage")]
    public int? AcclimationPercentage { get; init; }

    [JsonPropertyName("previousAcclimationPercentage")]
    public int? PreviousAcclimationPercentage { get; init; }

    [JsonPropertyName("altitudeAcclimationLocalTimestamp")]
    public DateTime? AltitudeAcclimationLocalTimestamp { get; init; }
}

/// <summary>Predicted race times, in seconds.</summary>
public record GarminRacePrediction
{
    [JsonPropertyName("userId")]
    public long UserId { get; init; }

    [JsonPropertyName("calendarDate")]
    public DateOnly? CalendarDate { get; init; }

    [JsonPropertyName("fromCalendarDate")]
    public DateOnly? FromCalendarDate { get; init; }

    [JsonPropertyName("toCalendarDate")]
    public DateOnly? ToCalendarDate { get; init; }

    [JsonPropertyName("time5K")]
    public int? Time5K { get; init; }

    [JsonPropertyName("time10K")]
    public int? Time10K { get; init; }

    [JsonPropertyName("timeHalfMarathon")]
    public int? TimeHalfMarathon { get; init; }

    [JsonPropertyName("timeMarathon")]
    public int? TimeMarathon { get; init; }
}

/// <summary>
/// One lactate threshold reading. Garmin sends speed and heart rate as separate entries,
/// so each entry fills only some of the values.
/// </summary>
public record GarminLactateThreshold
{
    [JsonPropertyName("userProfilePK")]
    public long UserProfilePk { get; init; }

    [JsonPropertyName("version")]
    public long Version { get; init; }

    [JsonPropertyName("sequence")]
    public long Sequence { get; init; }

    [JsonPropertyName("calendarDate")]
    public DateTime? CalendarDate { get; init; }

    [JsonPropertyName("speed")]
    public double? Speed { get; init; }

    /// <summary>Garmin spells this field <c>hearRate</c>.</summary>
    [JsonPropertyName("hearRate")]
    public int? HeartRate { get; init; }

    [JsonPropertyName("heartRateCycling")]
    public int? HeartRateCycling { get; init; }

    [JsonPropertyName("rowSpeed")]
    public double? RowSpeed { get; init; }

    [JsonPropertyName("heartRateRowing")]
    public int? HeartRateRowing { get; init; }
}

public record GarminFunctionalThresholdPower
{
    [JsonPropertyName("userProfilePK")]
    public long UserProfilePk { get; init; }

    [JsonPropertyName("version")]
    public long Version { get; init; }

    [JsonPropertyName("sequence")]
    public long Sequence { get; init; }

    [JsonPropertyName("calendarDate")]
    public DateTime? CalendarDate { get; init; }

    [JsonPropertyName("sport")]
    public string Sport { get; init; }

    /// <summary>In watts.</summary>
    [JsonPropertyName("functionalThresholdPower")]
    public int? FunctionalThresholdPower { get; init; }

    [JsonPropertyName("isStale")]
    public bool IsStale { get; init; }

    [JsonPropertyName("biometricSourceType")]
    public string BiometricSourceType { get; init; }
}