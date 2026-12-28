using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using Garmin.Connect.Models;

namespace Garmin.Connect;

public partial class GarminConnectClient
{
    private const string BadgeUrl = "/badge-service/badge";
    private const string BadgeChallengeUrl = "/badgechallenge-service";
    private const string AdHocChallengeUrl = "/adhocchallenge-service/adHocChallenge";
    private const string GoalUrl = "/goal-service/goal";
    private const string WellnessGoalUrl = "/wellness-service/wellness/wellness-goals/consolidated";
    private const string PersonalRecordServiceUrl = "/personalrecord-service";

    private static readonly string[] GoalStatuses = ["active", "future", "past"];
    private static readonly string[] UserGoalPeriods = ["DAILY", "SEVEN_DAYS"];
    private static readonly Regex GoalTypePattern = new("^[A-Z_]+$", RegexOptions.Compiled);

    // Guards the goals pagination against a server that never returns an empty page.
    private const int MaxGoalPages = 2000;

    #region Badges

    public Task<GarminBadge[]> GetEarnedBadges(CancellationToken cancellationToken = default) =>
        _context.GetAndDeserialize<GarminBadge[]>($"{BadgeUrl}/earned", cancellationToken);

    public Task<GarminBadge[]> GetAvailableBadges(CancellationToken cancellationToken = default) =>
        _context.GetAndDeserialize<GarminBadge[]>($"{BadgeUrl}/available?showExclusiveBadge=true", cancellationToken);

    public async Task<GarminBadge[]> GetInProgressBadges(CancellationToken cancellationToken = default)
    {
        var earned = await GetEarnedBadges(cancellationToken) ?? [];
        var available = await GetAvailableBadges(cancellationToken) ?? [];

        // An available badge carries the newer progress, so it replaces the earned one.
        var inProgress = new Dictionary<long, GarminBadge>();
        foreach (var badge in earned.Concat(available).Where(IsInProgress))
        {
            inProgress[badge.BadgeId] = badge;
        }

        return inProgress.Values.ToArray();
    }

    /// <summary>
    /// Started but not finished, or a repeatable badge earned fewer times than its limit.
    /// </summary>
    private static bool IsInProgress(GarminBadge badge)
    {
        if (badge.BadgeProgressValue is not > 0)
        {
            return false;
        }

        if (badge.BadgeProgressValue != badge.BadgeTargetValue)
        {
            return true;
        }

        return badge.BadgeLimitCount is { } limit && (badge.BadgeEarnedNumber ?? 0) < limit;
    }

    public async Task<GarminBadge[]> GetLatestEarnedBadges(int limit = 5, CancellationToken cancellationToken = default)
    {
        EnsurePositive(limit, nameof(limit));
        var displayName = await GetDisplayName(cancellationToken);

        return await _context.GetAndDeserialize<GarminBadge[]>(
            $"{BadgeUrl}/earned/latest/{displayName}?limit={limit}", cancellationToken);
    }

    public Task<GarminBadge> GetBadgeDetail(long badgeId, CancellationToken cancellationToken = default)
    {
        EnsurePositive(badgeId, nameof(badgeId));

        return _context.GetAndDeserialize<GarminBadge>($"{BadgeUrl}/detail/v3/{badgeId}", cancellationToken);
    }

    public Task<GarminBadgeAttributes> GetBadgeAttributes(CancellationToken cancellationToken = default) =>
        _context.GetAndDeserialize<GarminBadgeAttributes>($"{BadgeUrl}/attributes", cancellationToken);

    public async Task<GarminBadge[]> GetBadgesForActivity(long activityId, CancellationToken cancellationToken = default)
    {
        EnsurePositive(activityId, nameof(activityId));
        var displayName = await GetDisplayName(cancellationToken);

        return await _context.GetAndDeserialize<GarminBadge[]>(
            $"{BadgeUrl}/{displayName}/earned/activity/{activityId}", cancellationToken);
    }

    public async Task<GarminBadge[]> GetBadgesForDay(DateTime date, CancellationToken cancellationToken = default)
    {
        var displayName = await GetDisplayName(cancellationToken);

        return await _context.GetAndDeserialize<GarminBadge[]>(
            $"{BadgeUrl}/{displayName}/earned/dailysummary/{date:yyyy-MM-dd}", cancellationToken);
    }

    #endregion

    #region Challenges

    public Task<GarminAdHocChallenge[]> GetAdHocChallenges(int start = 0, int limit = 20,
        CancellationToken cancellationToken = default)
    {
        EnsureNotNegative(start, nameof(start));
        EnsurePositive(limit, nameof(limit));

        return _context.GetAndDeserialize<GarminAdHocChallenge[]>(
            $"{AdHocChallengeUrl}/historical?start={start}&limit={limit}", cancellationToken);
    }

    public Task<GarminAdHocChallenge[]> GetActiveAdHocChallenges(CancellationToken cancellationToken = default) =>
        _context.GetAndDeserialize<GarminAdHocChallenge[]>($"{AdHocChallengeUrl}/nonCompleted", cancellationToken);

    public Task<GarminBadgeChallenge[]> GetCompletedBadgeChallenges(int start = 1, int limit = 20,
        CancellationToken cancellationToken = default) =>
        GetBadgeChallenges("badgeChallenge/completed", start, limit, cancellationToken);

    public Task<GarminBadgeChallenge[]> GetAvailableBadgeChallenges(int start = 1, int limit = 20,
        CancellationToken cancellationToken = default) =>
        GetBadgeChallenges("badgeChallenge/available", start, limit, cancellationToken);

    public Task<GarminBadgeChallenge[]> GetNonCompletedBadgeChallenges(int start = 1, int limit = 20,
        CancellationToken cancellationToken = default) =>
        GetBadgeChallenges("badgeChallenge/non-completed", start, limit, cancellationToken);

    public Task<GarminBadgeChallenge[]> GetInProgressVirtualChallenges(int start = 1, int limit = 20,
        CancellationToken cancellationToken = default) =>
        GetBadgeChallenges("virtualChallenge/inProgress", start, limit, cancellationToken);

    public Task<GarminBadgeChallenge[]> GetAvailableVirtualChallenges(int start = 1, int limit = 100,
        CancellationToken cancellationToken = default) =>
        GetBadgeChallenges("virtualChallenge/available", start, limit, cancellationToken);

    public Task<GarminBadgeChallenge[]> GetCompletedVirtualChallenges(int start = 1, int limit = 100,
        CancellationToken cancellationToken = default) =>
        GetBadgeChallenges("virtualChallenge/completed", start, limit, cancellationToken, "&desc=true");

    public Task<GarminBadgeChallenge> GetBadgeChallenge(string challengeUuid, CancellationToken cancellationToken = default)
    {
        EnsureProvided(challengeUuid, nameof(challengeUuid));

        return _context.GetAndDeserialize<GarminBadgeChallenge>(
            $"{BadgeChallengeUrl}/badgeChallenge/{Uri.EscapeDataString(challengeUuid)}", cancellationToken);
    }

    private Task<GarminBadgeChallenge[]> GetBadgeChallenges(string path, int start, int limit,
        CancellationToken cancellationToken, string extraQuery = "")
    {
        // Garmin counts these pages from 1, unlike ad hoc challenges.
        EnsurePositive(start, nameof(start));
        EnsurePositive(limit, nameof(limit));

        return _context.GetAndDeserialize<GarminBadgeChallenge[]>(
            $"{BadgeChallengeUrl}/{path}?start={start}&limit={limit}{extraQuery}", cancellationToken);
    }

    #endregion

    #region Goals

    /// <param name="status"><c>active</c>, <c>future</c> or <c>past</c>.</param>
    public async Task<GarminGoal[]> GetGoals(string status = "active", CancellationToken cancellationToken = default)
    {
        if (!GoalStatuses.Contains(status))
        {
            throw new ArgumentException($"{nameof(status)} must be one of {string.Join(", ", GoalStatuses)}.", nameof(status));
        }

        const int pageSize = 30;
        var goals = new List<GarminGoal>();

        for (var page = 0; page < MaxGoalPages; page++)
        {
            var start = 1 + page * pageSize;
            var batch = await _context.GetAndDeserialize<GarminGoal[]>(
                $"{GoalUrl}/goals?status={status}&start={start}&limit={pageSize}&sortOrder=asc", cancellationToken);

            if (batch is not { Length: > 0 })
            {
                return goals.ToArray();
            }

            goals.AddRange(batch);
        }

        throw new InvalidOperationException($"Garmin kept returning goals after {MaxGoalPages} pages.");
    }

    public Task<GarminWellnessGoal> GetStepsGoal(DateTime date, CancellationToken cancellationToken = default) =>
        _context.GetAndDeserialize<GarminWellnessGoal>($"{WellnessGoalUrl}/steps/{date:yyyy-MM-dd}", cancellationToken);

    public Task<GarminWellnessGoal> GetPushesGoal(DateTime date, CancellationToken cancellationToken = default) =>
        _context.GetAndDeserialize<GarminWellnessGoal>($"{WellnessGoalUrl}/pushes/{date:yyyy-MM-dd}", cancellationToken);

    public Task<GarminEffectiveGoal[]> GetEffectiveGoals(DateTime date, CancellationToken cancellationToken = default) =>
        _context.GetAndDeserialize<GarminEffectiveGoal[]>($"{GoalUrl}/user/effective/{date:yyyy-MM-dd}", cancellationToken);

    /// <param name="goalType">Such as <c>STEPS</c>, <c>FLOORS_CLIMBED</c> or <c>WEIGHT_GRAMS</c>.</param>
    public Task<GarminEffectiveGoal> GetEffectiveGoal(string goalType, DateTime date,
        CancellationToken cancellationToken = default)
    {
        var slug = GoalTypeSlug(NormalizeGoalType(goalType, nameof(goalType)));

        return _context.GetAndDeserialize<GarminEffectiveGoal>(
            $"{GoalUrl}/user/effective/{slug}/{date:yyyy-MM-dd}", cancellationToken);
    }

    public Task<GarminUserGoal[]> GetUserGoals(CancellationToken cancellationToken = default) =>
        _context.GetAndDeserialize<GarminUserGoal[]>($"{GoalUrl}/user", cancellationToken);

    /// <param name="goalType">Such as <c>STEPS</c>, <c>FLOORS_CLIMBED</c> or <c>INTENSITY_MINUTES</c>.</param>
    /// <param name="trackingPeriod"><c>DAILY</c> or <c>SEVEN_DAYS</c>.</param>
    public Task<GarminUserGoal> GetUserGoal(string goalType, string trackingPeriod = "DAILY",
        CancellationToken cancellationToken = default)
    {
        var type = NormalizeGoalType(goalType, nameof(goalType));
        var period = trackingPeriod?.Trim().ToUpperInvariant();
        if (!UserGoalPeriods.Contains(period))
        {
            throw new ArgumentException(
                $"{nameof(trackingPeriod)} must be one of {string.Join(", ", UserGoalPeriods)}.", nameof(trackingPeriod));
        }

        return _context.GetAndDeserialize<GarminUserGoal>($"{GoalUrl}/user/{type}/{period}", cancellationToken);
    }

    public Task<GarminWeightGoal> GetWeightGoal(DateTime startDate, DateTime endDate,
        CancellationToken cancellationToken = default)
    {
        EnsureDateRange(startDate, endDate);

        return _context.GetAndDeserialize<GarminWeightGoal>(
            $"{GoalUrl}/user/effective/weightgoal/{startDate:yyyy-MM-dd}/{endDate:yyyy-MM-dd}", cancellationToken);
    }

    private static string NormalizeGoalType(string goalType, string paramName)
    {
        var normalized = goalType?.Trim().ToUpperInvariant();
        if (string.IsNullOrEmpty(normalized) || !GoalTypePattern.IsMatch(normalized))
        {
            throw new ArgumentException($"{paramName} must be letters and underscores, such as STEPS.", paramName);
        }

        return normalized;
    }

    /// <summary>
    /// The effective goal path wants <c>floors-climbed</c> for <c>FLOORS_CLIMBED</c>, except for
    /// <c>WEIGHT_GRAMS</c>. Garmin answers 400 "Invalid UsergoalType" to the other form.
    /// </summary>
    private static string GoalTypeSlug(string goalType) =>
        goalType == "WEIGHT_GRAMS" ? goalType : goalType.ToLowerInvariant().Replace('_', '-');

    #endregion

    #region Personal records

    public async Task<GarminPersonalRecord[]> GetPersonalRecordCandidates(CancellationToken cancellationToken = default)
    {
        var displayName = await GetDisplayName(cancellationToken);

        return await _context.GetAndDeserialize<GarminPersonalRecord[]>(
            $"{PersonalRecordServiceUrl}/personalrecordcandidate/{displayName}", cancellationToken);
    }

    public async Task<GarminPersonalRecordType[]> GetPersonalRecordTypes(CancellationToken cancellationToken = default)
    {
        var displayName = await GetDisplayName(cancellationToken);

        return await _context.GetAndDeserialize<GarminPersonalRecordType[]>(
            $"{PersonalRecordServiceUrl}/personalrecordtype/prtypes/{displayName}", cancellationToken);
    }

    public Task<GarminPersonalRecord[]> GetPersonalRecordsForActivity(long activityId,
        CancellationToken cancellationToken = default)
    {
        EnsurePositive(activityId, nameof(activityId));

        return _context.GetAndDeserialize<GarminPersonalRecord[]>(
            $"{PersonalRecordServiceUrl}/personalrecord/prByActivityId/{activityId}", cancellationToken);
    }

    public Task<GarminPersonalRecord[]> GetPersonalRecordCandidatesForActivity(long activityId,
        CancellationToken cancellationToken = default)
    {
        EnsurePositive(activityId, nameof(activityId));

        return _context.GetAndDeserialize<GarminPersonalRecord[]>(
            $"{PersonalRecordServiceUrl}/personalrecordcandidate/activity/{activityId}", cancellationToken);
    }

    #endregion

    private async Task<string> GetDisplayName(CancellationToken cancellationToken)
    {
        var profile = await GetSocialProfile(cancellationToken)
                      ?? throw new InvalidOperationException("Social profile could not be loaded.");

        return Uri.EscapeDataString(profile.DisplayName);
    }

    private static void EnsurePositive(long value, string paramName)
    {
        if (value <= 0)
        {
            throw new ArgumentOutOfRangeException(paramName, value, $"{paramName} must be positive.");
        }
    }

    private static void EnsureNotNegative(int value, string paramName)
    {
        if (value < 0)
        {
            throw new ArgumentOutOfRangeException(paramName, value, $"{paramName} must not be negative.");
        }
    }
}