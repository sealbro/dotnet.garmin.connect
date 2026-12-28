using System;
using System.Text.Json.Serialization;
using Garmin.Connect.Converters;

namespace Garmin.Connect.Models;

/// <summary>An activity goal, such as running 30 km in seven days.</summary>
public record GarminGoal
{
    [JsonPropertyName("id")]
    public long Id { get; init; }

    [JsonPropertyName("name")]
    public string Name { get; init; }

    /// <summary>What is counted, such as <c>distance_accumulation</c> or <c>count_accumulation</c>.</summary>
    [JsonPropertyName("type")]
    public string Type { get; init; }

    [JsonPropertyName("activityType")]
    public string ActivityType { get; init; }

    /// <summary>Such as <c>seven_days</c> or <c>thirty_days</c>.</summary>
    [JsonPropertyName("period")]
    public string Period { get; init; }

    [JsonPropertyName("privacy")]
    public string Privacy { get; init; }

    [JsonPropertyName("startDate")]
    [JsonConverter(typeof(DateOnlyConverter))]
    public DateOnly StartDate { get; init; }

    [JsonPropertyName("endDate")]
    [JsonConverter(typeof(DateOnlyConverter))]
    public DateOnly EndDate { get; init; }

    [JsonPropertyName("distanceInMeters")]
    public double? DistanceInMeters { get; init; }

    [JsonPropertyName("durationInSeconds")]
    public double? DurationInSeconds { get; init; }

    [JsonPropertyName("caloriesInKiloCalories")]
    public double? CaloriesInKiloCalories { get; init; }

    [JsonPropertyName("numberOfActivities")]
    public int? NumberOfActivities { get; init; }

    [JsonPropertyName("progress")]
    public GarminGoalAmount Progress { get; init; }

    [JsonPropertyName("remaining")]
    public GarminGoalAmount Remaining { get; init; }

    [JsonPropertyName("overage")]
    public GarminGoalAmount Overage { get; init; }

    [JsonPropertyName("active")]
    public bool Active { get; init; }

    [JsonPropertyName("completed")]
    public bool Completed { get; init; }
}

public record GarminGoalAmount
{
    [JsonPropertyName("percent")]
    public int Percent { get; init; }

    [JsonPropertyName("days")]
    public int Days { get; init; }

    [JsonPropertyName("distanceInMeters")]
    public double? DistanceInMeters { get; init; }

    [JsonPropertyName("durationInSeconds")]
    public double? DurationInSeconds { get; init; }

    [JsonPropertyName("caloriesInKiloCalories")]
    public double? CaloriesInKiloCalories { get; init; }

    [JsonPropertyName("numberOfActivities")]
    public int? NumberOfActivities { get; init; }
}

/// <summary>A daily wellness goal set in Garmin Connect, such as steps or floors climbed.</summary>
public record GarminUserGoal
{
    [JsonPropertyName("userGoalPk")]
    public long UserGoalPk { get; init; }

    [JsonPropertyName("userProfilePk")]
    public long UserProfilePk { get; init; }

    /// <summary>Such as <c>MANUAL</c>, or <c>MY_AUTO</c> when the device adjusts it.</summary>
    [JsonPropertyName("userGoalCategory")]
    public string UserGoalCategory { get; init; }

    /// <summary>Such as <c>STEPS</c>, <c>FLOORS_CLIMBED</c>, <c>INTENSITY_MINUTES</c> or <c>WEIGHT_GRAMS</c>.</summary>
    [JsonPropertyName("userGoalType")]
    public string UserGoalType { get; init; }

    /// <summary><c>DAILY</c> or <c>SEVEN_DAYS</c>.</summary>
    [JsonPropertyName("trackingPeriodType")]
    public string TrackingPeriodType { get; init; }

    [JsonPropertyName("startDate")]
    [JsonConverter(typeof(DateOnlyConverter))]
    public DateOnly StartDate { get; init; }

    [JsonPropertyName("endDate")]
    public DateOnly? EndDate { get; init; }

    [JsonPropertyName("goalName")]
    public string GoalName { get; init; }

    [JsonPropertyName("goalValue")]
    public double GoalValue { get; init; }

    [JsonPropertyName("activityTypePk")]
    public long? ActivityTypePk { get; init; }

    [JsonPropertyName("createDate")]
    public DateTime? CreateDate { get; init; }

    [JsonPropertyName("updateDate")]
    public DateTime? UpdateDate { get; init; }
}

public record GarminWeightGoal
{
    [JsonPropertyName("userGoals")]
    public GarminUserGoal[] UserGoals { get; init; }
}

/// <summary>The goal value in effect on a day.</summary>
public record GarminEffectiveGoal
{
    [JsonPropertyName("goalType")]
    public string GoalType { get; init; }

    [JsonPropertyName("goalValue")]
    public double GoalValue { get; init; }
}

/// <summary>A daily steps or pushes goal, as set on the device and in Garmin Connect.</summary>
public record GarminWellnessGoal
{
    [JsonPropertyName("goalType")]
    public string GoalType { get; init; }

    [JsonPropertyName("deviceGoal")]
    public long DeviceGoal { get; init; }

    [JsonPropertyName("userGoal")]
    public long UserGoal { get; init; }

    [JsonPropertyName("syncedToDevice")]
    public bool SyncedToDevice { get; init; }

    [JsonPropertyName("effective")]
    public string Effective { get; init; }

    [JsonPropertyName("userGoalCategory")]
    public string UserGoalCategory { get; init; }
}