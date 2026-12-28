using System;
using System.Text.Json.Serialization;

namespace Garmin.Connect.Models;

public record GarminPersonalInformation
{
    [JsonPropertyName("userInfo")]
    public GarminPersonalUserInfo UserInfo { get; init; }

    [JsonPropertyName("biometricProfile")]
    public GarminBiometricProfile BiometricProfile { get; init; }
}

public record GarminPersonalUserInfo
{
    [JsonPropertyName("birthDate")]
    public DateOnly? BirthDate { get; init; }

    [JsonPropertyName("genderType")]
    public string GenderType { get; init; }

    [JsonPropertyName("email")]
    public string Email { get; init; }

    [JsonPropertyName("locale")]
    public string Locale { get; init; }

    [JsonPropertyName("timeZone")]
    public string TimeZone { get; init; }

    [JsonPropertyName("age")]
    public int? Age { get; init; }

    [JsonPropertyName("countryCode")]
    public string CountryCode { get; init; }
}

public record GarminBiometricProfile
{
    [JsonPropertyName("userId")]
    public long UserId { get; init; }

    /// <summary>In centimeters.</summary>
    [JsonPropertyName("height")]
    public double? Height { get; init; }

    /// <summary>In grams.</summary>
    [JsonPropertyName("weight")]
    public double? Weight { get; init; }

    [JsonPropertyName("vo2Max")]
    public double? Vo2Max { get; init; }

    [JsonPropertyName("vo2MaxCycling")]
    public double? Vo2MaxCycling { get; init; }

    [JsonPropertyName("vo2MaxRowing")]
    public double? Vo2MaxRowing { get; init; }

    [JsonPropertyName("lactateThresholdHeartRate")]
    public double? LactateThresholdHeartRate { get; init; }

    [JsonPropertyName("activityClass")]
    public int? ActivityClass { get; init; }

    [JsonPropertyName("functionalThresholdPower")]
    public double? FunctionalThresholdPower { get; init; }

    [JsonPropertyName("criticalSwimSpeed")]
    public double? CriticalSwimSpeed { get; init; }
}