using System;
using System.Text.Json.Serialization;

namespace Garmin.Connect.Models;

public record GarminBadge
{
    [JsonPropertyName("badgeId")]
    public long BadgeId { get; init; }

    [JsonPropertyName("badgeKey")]
    public string BadgeKey { get; init; }

    [JsonPropertyName("badgeName")]
    public string BadgeName { get; init; }

    [JsonPropertyName("badgeUuid")]
    public string BadgeUuid { get; init; }

    [JsonPropertyName("badgeCategoryId")]
    public long BadgeCategoryId { get; init; }

    [JsonPropertyName("badgeDifficultyId")]
    public long BadgeDifficultyId { get; init; }

    [JsonPropertyName("badgePoints")]
    public int BadgePoints { get; init; }

    [JsonPropertyName("badgeTypeIds")]
    public long[] BadgeTypeIds { get; init; }

    [JsonPropertyName("badgeSeriesId")]
    public long? BadgeSeriesId { get; init; }

    [JsonPropertyName("badgeStartDate")]
    public DateTime? BadgeStartDate { get; init; }

    [JsonPropertyName("badgeEndDate")]
    public DateTime? BadgeEndDate { get; init; }

    [JsonPropertyName("userProfileId")]
    public long? UserProfileId { get; init; }

    [JsonPropertyName("fullName")]
    public string FullName { get; init; }

    [JsonPropertyName("displayName")]
    public string DisplayName { get; init; }

    [JsonPropertyName("badgeEarnedDate")]
    public DateTime? BadgeEarnedDate { get; init; }

    [JsonPropertyName("badgeEarnedNumber")]
    public int? BadgeEarnedNumber { get; init; }

    /// <summary>How many times the badge can be earned, or null when there is no limit.</summary>
    [JsonPropertyName("badgeLimitCount")]
    public int? BadgeLimitCount { get; init; }

    [JsonPropertyName("premium")]
    public bool Premium { get; init; }

    [JsonPropertyName("reprocessable")]
    public bool Reprocessable { get; init; }

    [JsonPropertyName("badgeIsViewed")]
    public bool? BadgeIsViewed { get; init; }

    [JsonPropertyName("badgeProgressValue")]
    public double? BadgeProgressValue { get; init; }

    [JsonPropertyName("badgeTargetValue")]
    public double? BadgeTargetValue { get; init; }

    [JsonPropertyName("badgeUnitId")]
    public long? BadgeUnitId { get; init; }

    [JsonPropertyName("badgeAssocTypeId")]
    public long BadgeAssocTypeId { get; init; }

    [JsonPropertyName("badgeAssocType")]
    public string BadgeAssocType { get; init; }

    /// <summary>Id of what earned the badge, such as an activity id, as Garmin sends it: a string.</summary>
    [JsonPropertyName("badgeAssocDataId")]
    public string BadgeAssocDataId { get; init; }

    [JsonPropertyName("badgeAssocDataName")]
    public string BadgeAssocDataName { get; init; }

    [JsonPropertyName("earnedByMe")]
    public bool EarnedByMe { get; init; }

    [JsonPropertyName("userJoined")]
    public bool? UserJoined { get; init; }

    [JsonPropertyName("badgeChallengeStatusId")]
    public long? BadgeChallengeStatusId { get; init; }

    [JsonPropertyName("createDate")]
    public DateTime? CreateDate { get; init; }

    /// <summary>Only filled by <c>GetBadgeDetail</c>.</summary>
    [JsonPropertyName("relatedBadges")]
    public GarminRelatedBadge[] RelatedBadges { get; init; }
}

public record GarminRelatedBadge
{
    [JsonPropertyName("badgeId")]
    public long BadgeId { get; init; }

    [JsonPropertyName("badgeKey")]
    public string BadgeKey { get; init; }

    [JsonPropertyName("badgeUuid")]
    public string BadgeUuid { get; init; }

    [JsonPropertyName("badgeName")]
    public string BadgeName { get; init; }

    [JsonPropertyName("badgeCategoryId")]
    public long BadgeCategoryId { get; init; }

    [JsonPropertyName("badgeDifficultyId")]
    public long BadgeDifficultyId { get; init; }

    [JsonPropertyName("badgePoints")]
    public int BadgePoints { get; init; }

    [JsonPropertyName("badgeTypeIds")]
    public long[] BadgeTypeIds { get; init; }

    [JsonPropertyName("earnedByMe")]
    public bool EarnedByMe { get; init; }
}

/// <summary>Lookup tables that name the ids used on <see cref="GarminBadge"/>.</summary>
public record GarminBadgeAttributes
{
    [JsonPropertyName("badgeTypes")]
    public GarminBadgeType[] BadgeTypes { get; init; }

    [JsonPropertyName("badgeCategories")]
    public GarminBadgeCategory[] BadgeCategories { get; init; }

    [JsonPropertyName("badgeDifficulties")]
    public GarminBadgeDifficulty[] BadgeDifficulties { get; init; }

    [JsonPropertyName("badgeUnits")]
    public GarminBadgeUnit[] BadgeUnits { get; init; }

    [JsonPropertyName("badgeAssocTypes")]
    public GarminBadgeAssocType[] BadgeAssocTypes { get; init; }
}

public record GarminBadgeType
{
    [JsonPropertyName("badgeTypeId")]
    public long BadgeTypeId { get; init; }

    [JsonPropertyName("badgeTypeKey")]
    public string BadgeTypeKey { get; init; }
}

public record GarminBadgeCategory
{
    [JsonPropertyName("badgeCategoryId")]
    public long BadgeCategoryId { get; init; }

    [JsonPropertyName("badgeCategoryKey")]
    public string BadgeCategoryKey { get; init; }
}

public record GarminBadgeDifficulty
{
    [JsonPropertyName("badgeDifficultyId")]
    public long BadgeDifficultyId { get; init; }

    [JsonPropertyName("badgeDifficultyKey")]
    public string BadgeDifficultyKey { get; init; }

    [JsonPropertyName("badgePoints")]
    public int BadgePoints { get; init; }
}

public record GarminBadgeUnit
{
    [JsonPropertyName("badgeUnitId")]
    public long BadgeUnitId { get; init; }

    [JsonPropertyName("badgeUnitKey")]
    public string BadgeUnitKey { get; init; }
}

public record GarminBadgeAssocType
{
    [JsonPropertyName("badgeAssocTypeId")]
    public long BadgeAssocTypeId { get; init; }

    [JsonPropertyName("badgeAssocTypeKey")]
    public string BadgeAssocTypeKey { get; init; }
}