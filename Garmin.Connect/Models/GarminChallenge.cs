using System;
using System.Text.Json.Serialization;

namespace Garmin.Connect.Models;

/// <summary>A challenge that awards a badge: a monthly badge challenge or a virtual one, such as a climb.</summary>
public record GarminBadgeChallenge
{
    [JsonPropertyName("uuid")]
    public string Uuid { get; init; }

    [JsonPropertyName("badgeChallengeName")]
    public string BadgeChallengeName { get; init; }

    [JsonPropertyName("challengeCategoryId")]
    public long ChallengeCategoryId { get; init; }

    [JsonPropertyName("badgeChallengeStatusId")]
    public long BadgeChallengeStatusId { get; init; }

    [JsonPropertyName("startDate")]
    public DateTime? StartDate { get; init; }

    [JsonPropertyName("endDate")]
    public DateTime? EndDate { get; init; }

    [JsonPropertyName("createDate")]
    public DateTime? CreateDate { get; init; }

    [JsonPropertyName("updateDate")]
    public DateTime? UpdateDate { get; init; }

    [JsonPropertyName("badgeId")]
    public long BadgeId { get; init; }

    [JsonPropertyName("badgeKey")]
    public string BadgeKey { get; init; }

    [JsonPropertyName("badgeUuid")]
    public string BadgeUuid { get; init; }

    [JsonPropertyName("badgePoints")]
    public int BadgePoints { get; init; }

    [JsonPropertyName("badgeUnitId")]
    public long BadgeUnitId { get; init; }

    [JsonPropertyName("badgeProgressValue")]
    public double? BadgeProgressValue { get; init; }

    [JsonPropertyName("badgeTargetValue")]
    public double? BadgeTargetValue { get; init; }

    [JsonPropertyName("badgeEarnedDate")]
    public DateTime? BadgeEarnedDate { get; init; }

    [JsonPropertyName("badgeTypeIds")]
    public long[] BadgeTypeIds { get; init; }

    [JsonPropertyName("userJoined")]
    public bool UserJoined { get; init; }

    [JsonPropertyName("joinable")]
    public bool Joinable { get; init; }

    [JsonPropertyName("limitedCapacity")]
    public bool LimitedCapacity { get; init; }

    [JsonPropertyName("premium")]
    public bool Premium { get; init; }

    [JsonPropertyName("challengeCategoryImageId")]
    public long? ChallengeCategoryImageId { get; init; }

    [JsonPropertyName("challengeGroupPk")]
    public long? ChallengeGroupPk { get; init; }

    [JsonPropertyName("approximateValue")]
    public long? ApproximateValue { get; init; }

    [JsonPropertyName("partnerName")]
    public string PartnerName { get; init; }

    [JsonPropertyName("partnerRewardUrl")]
    public string PartnerRewardUrl { get; init; }
}

/// <summary>A challenge between connections, such as who walks the most steps in a month.</summary>
public record GarminAdHocChallenge
{
    [JsonPropertyName("uuid")]
    public string Uuid { get; init; }

    [JsonPropertyName("adHocChallengeName")]
    public string AdHocChallengeName { get; init; }

    [JsonPropertyName("adHocChallengeDesc")]
    public string AdHocChallengeDesc { get; init; }

    [JsonPropertyName("socialChallengeStatusId")]
    public long SocialChallengeStatusId { get; init; }

    [JsonPropertyName("socialChallengeActivityTypeId")]
    public long SocialChallengeActivityTypeId { get; init; }

    [JsonPropertyName("socialChallengeType")]
    public long SocialChallengeType { get; init; }

    [JsonPropertyName("ownerUserProfileId")]
    public long OwnerUserProfileId { get; init; }

    [JsonPropertyName("startDate")]
    public DateTime? StartDate { get; init; }

    [JsonPropertyName("endDate")]
    public DateTime? EndDate { get; init; }

    [JsonPropertyName("durationTypeId")]
    public long DurationTypeId { get; init; }

    [JsonPropertyName("userRanking")]
    public int? UserRanking { get; init; }

    [JsonPropertyName("playerCount")]
    public int? PlayerCount { get; init; }

    [JsonPropertyName("inviteeCount")]
    public int? InviteeCount { get; init; }

    [JsonPropertyName("isChallengeCommentDisabled")]
    public bool IsChallengeCommentDisabled { get; init; }
}