using System.Text.Json.Serialization;

namespace Garmin.Connect.Models;

/// <summary>Which device Garmin uses for training status, and the other devices that could be.</summary>
public record GarminPrimaryTrainingDevice
{
    [JsonPropertyName("PrimaryTrainingDevice")]
    public GarminDeviceReference PrimaryTrainingDevice { get; init; }

    [JsonPropertyName("PrimaryTrainingDevices")]
    public GarminDeviceWeights PrimaryTrainingDevices { get; init; }

    [JsonPropertyName("WearableDevices")]
    public GarminDeviceWeights WearableDevices { get; init; }

    [JsonPropertyName("TrainingStatusOnlyDevices")]
    public GarminDeviceWeights TrainingStatusOnlyDevices { get; init; }

    [JsonPropertyName("RegisteredDevices")]
    public GarminDevice[] RegisteredDevices { get; init; }
}

public record GarminDeviceReference
{
    [JsonPropertyName("deviceId")]
    public long DeviceId { get; init; }
}

public record GarminDeviceWeights
{
    [JsonPropertyName("deviceWeights")]
    public GarminDeviceWeight[] DeviceWeights { get; init; }
}

public record GarminDeviceWeight
{
    [JsonPropertyName("deviceId")]
    public long DeviceId { get; init; }

    [JsonPropertyName("displayName")]
    public string DisplayName { get; init; }

    [JsonPropertyName("imageUrl")]
    public string ImageUrl { get; init; }

    [JsonPropertyName("weight")]
    public int Weight { get; init; }

    [JsonPropertyName("primaryTrainingCapable")]
    public bool PrimaryTrainingCapable { get; init; }

    [JsonPropertyName("lhaBackupCapable")]
    public bool LhaBackupCapable { get; init; }

    [JsonPropertyName("primaryWearableDevice")]
    public bool PrimaryWearableDevice { get; init; }
}