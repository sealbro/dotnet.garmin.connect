using System;
using System.Linq;
using System.Threading.Tasks;
using Garmin.Connect.Models;

namespace Garmin.Connect.Tests.Integrations;

/// <summary>
/// Read-only. Which lists are filled depends on the account, so only data every account has,
/// such as the lookup tables, is asserted non-empty.
/// </summary>
[NotInParallel("Garmin Integrations")]
public class AchievementsTests
{
    private readonly Lazy<Task<GarminActivity[]>> _lazyActivities =
        new(() => LazyClient.Garmin.Value.GetActivities(0, 1));

    private readonly IGarminConnectClient _garmin = LazyClient.Garmin.Value;

    [Test]
    public async Task GetEarnedBadges_NotNull()
    {
        var badges = await _garmin.GetEarnedBadges(TestContext.Current!.Execution.CancellationToken);

        await Assert.That(badges).IsNotNull();
        await Assert.That(badges.All(b => b.EarnedByMe)).IsTrue();
    }

    [Test]
    public async Task GetAvailableBadges_NotEmpty()
    {
        var badges = await _garmin.GetAvailableBadges(TestContext.Current!.Execution.CancellationToken);

        await Assert.That(badges).IsNotEmpty();
    }

    [Test]
    public async Task GetInProgressBadges_HaveProgress()
    {
        var badges = await _garmin.GetInProgressBadges(TestContext.Current!.Execution.CancellationToken);

        await Assert.That(badges).IsNotNull();
        await Assert.That(badges.All(b => b.BadgeProgressValue > 0)).IsTrue();
    }

    [Test]
    public async Task GetLatestEarnedBadges_AtMostLimit()
    {
        var badges = await _garmin.GetLatestEarnedBadges(3, TestContext.Current!.Execution.CancellationToken);

        await Assert.That(badges).IsNotNull();
        await Assert.That(badges.Length).IsLessThanOrEqualTo(3);
    }

    [Test]
    public async Task GetBadgeDetail_ReturnsRequestedBadge()
    {
        var ct = TestContext.Current!.Execution.CancellationToken;
        var badgeId = (await _garmin.GetAvailableBadges(ct))[0].BadgeId;

        var badge = await _garmin.GetBadgeDetail(badgeId, ct);

        await Assert.That(badge.BadgeId).IsEqualTo(badgeId);
    }

    [Test]
    public async Task GetBadgeAttributes_NotEmpty()
    {
        var attributes = await _garmin.GetBadgeAttributes(TestContext.Current!.Execution.CancellationToken);

        await Assert.That(attributes.BadgeCategories).IsNotEmpty();
        await Assert.That(attributes.BadgeDifficulties).IsNotEmpty();
    }

    [Test]
    public async Task GetBadgesForActivity_NotNull()
    {
        var activity = (await _lazyActivities.Value)[0];

        var badges = await _garmin.GetBadgesForActivity(activity.ActivityId, TestContext.Current!.Execution.CancellationToken);

        await Assert.That(badges).IsNotNull();
    }

    [Test]
    public async Task GetBadgesForDay_NotNull()
    {
        var badges = await _garmin.GetBadgesForDay(DateTime.Today, TestContext.Current!.Execution.CancellationToken);

        await Assert.That(badges).IsNotNull();
    }

    [Test]
    public async Task GetAdHocChallenges_NotNull()
    {
        var ct = TestContext.Current!.Execution.CancellationToken;

        await Assert.That(await _garmin.GetAdHocChallenges(0, 5, ct)).IsNotNull();
        await Assert.That(await _garmin.GetActiveAdHocChallenges(ct)).IsNotNull();
    }

    [Test]
    public async Task GetBadgeChallenges_NotNull()
    {
        var ct = TestContext.Current!.Execution.CancellationToken;

        await Assert.That(await _garmin.GetCompletedBadgeChallenges(1, 5, ct)).IsNotNull();
        await Assert.That(await _garmin.GetAvailableBadgeChallenges(1, 5, ct)).IsNotNull();
        await Assert.That(await _garmin.GetNonCompletedBadgeChallenges(1, 5, ct)).IsNotNull();
    }

    [Test]
    public async Task GetVirtualChallenges_NotNull()
    {
        var ct = TestContext.Current!.Execution.CancellationToken;

        await Assert.That(await _garmin.GetInProgressVirtualChallenges(1, 5, ct)).IsNotNull();
        await Assert.That(await _garmin.GetAvailableVirtualChallenges(1, 5, ct)).IsNotNull();
        await Assert.That(await _garmin.GetCompletedVirtualChallenges(1, 5, ct)).IsNotNull();
    }

    [Test]
    public async Task GetBadgeChallenge_ReturnsRequestedChallenge()
    {
        var ct = TestContext.Current!.Execution.CancellationToken;
        var challenges = await _garmin.GetAvailableVirtualChallenges(1, 1, ct);
        if (challenges is not { Length: > 0 })
        {
            Skip.Test("No virtual challenge to look up on this account");
        }

        var challenge = await _garmin.GetBadgeChallenge(challenges[0].Uuid, ct);

        await Assert.That(challenge.Uuid).IsEqualTo(challenges[0].Uuid);
    }

    [Test]
    public async Task GetGoals_MatchStatus()
    {
        var ct = TestContext.Current!.Execution.CancellationToken;

        var active = await _garmin.GetGoals("active", ct);
        var past = await _garmin.GetGoals("past", ct);

        await Assert.That(active.All(g => g.Active)).IsTrue();
        await Assert.That(past.Any(g => g.Active)).IsFalse();
    }

    [Test]
    public async Task GetWellnessGoals_ForToday()
    {
        var ct = TestContext.Current!.Execution.CancellationToken;

        var steps = await _garmin.GetStepsGoal(DateTime.Today, ct);
        var pushes = await _garmin.GetPushesGoal(DateTime.Today, ct);

        await Assert.That(steps.GoalType).IsEqualTo("STEPS");
        await Assert.That(pushes.GoalType).IsEqualTo("PUSHES");
    }

    [Test]
    public async Task GetEffectiveGoals_NotNull()
    {
        var ct = TestContext.Current!.Execution.CancellationToken;

        await Assert.That(await _garmin.GetEffectiveGoals(DateTime.Today, ct)).IsNotNull();

        var steps = await _garmin.GetEffectiveGoal("STEPS", DateTime.Today, ct);
        await Assert.That(steps.GoalType).IsEqualTo("STEPS");
    }

    [Test]
    public async Task GetUserGoals_IncludeSteps()
    {
        var ct = TestContext.Current!.Execution.CancellationToken;

        var goals = await _garmin.GetUserGoals(ct);
        var steps = await _garmin.GetUserGoal("steps", "daily", ct);

        await Assert.That(goals).IsNotNull();
        await Assert.That(steps.UserGoalType).IsEqualTo("STEPS");
    }

    [Test]
    public async Task GetWeightGoal_NotNull()
    {
        var goal = await _garmin.GetWeightGoal(DateTime.Today.AddDays(-30), DateTime.Today,
            TestContext.Current!.Execution.CancellationToken);

        await Assert.That(goal).IsNotNull();
    }

    [Test]
    public async Task GetPersonalRecordTypes_NotEmpty()
    {
        var types = await _garmin.GetPersonalRecordTypes(TestContext.Current!.Execution.CancellationToken);

        await Assert.That(types).IsNotEmpty();
    }

    [Test]
    public async Task GetPersonalRecordCandidates_AreCandidates()
    {
        var candidates = await _garmin.GetPersonalRecordCandidates(TestContext.Current!.Execution.CancellationToken);

        await Assert.That(candidates).IsNotNull();
        await Assert.That(candidates.All(c => c.Status == "CANDIDATE")).IsTrue();
    }

    [Test]
    public async Task GetPersonalRecordsForActivity_NotNull()
    {
        var ct = TestContext.Current!.Execution.CancellationToken;
        var activity = (await _lazyActivities.Value)[0];

        await Assert.That(await _garmin.GetPersonalRecordsForActivity(activity.ActivityId, ct)).IsNotNull();
        await Assert.That(await _garmin.GetPersonalRecordCandidatesForActivity(activity.ActivityId, ct)).IsNotNull();
    }
}