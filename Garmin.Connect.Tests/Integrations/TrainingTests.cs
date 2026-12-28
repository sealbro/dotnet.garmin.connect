using System;
using System.Linq;
using System.Threading.Tasks;
using Garmin.Connect.Models;

namespace Garmin.Connect.Tests.Integrations;

/// <summary>
/// Read-only. What Garmin fills depends on the account's devices, so most tests only check the
/// response parses, and assert values only where every account has them.
/// </summary>
[NotInParallel("Garmin Integrations")]
public class TrainingTests
{
    private readonly Lazy<Task<GarminActivity[]>> _lazyActivities =
        new(() => LazyClient.Garmin.Value.GetActivities(0, 1));

    private readonly IGarminConnectClient _garmin = LazyClient.Garmin.Value;

    [Test]
    public async Task GetTrainingReadiness_NotNull()
    {
        var readiness = await _garmin.GetTrainingReadiness(DateTime.Today, TestContext.Current!.Execution.CancellationToken);

        await Assert.That(readiness).IsNotNull();
    }

    [Test]
    public async Task GetTrainingStatus_ForUser()
    {
        var status = await _garmin.GetTrainingStatus(DateTime.Today, TestContext.Current!.Execution.CancellationToken);

        await Assert.That(status.UserId).IsNotEqualTo(0);
    }

    [Test]
    public async Task GetMaxMetrics_NotNull()
    {
        var metrics = await _garmin.GetMaxMetrics(DateTime.Today.AddDays(-7), DateTime.Today,
            TestContext.Current!.Execution.CancellationToken);

        await Assert.That(metrics).IsNotNull();
    }

    [Test]
    public async Task GetMaxMetrics_StartAfterEnd_Throws()
    {
        await Assert.That(async () => await _garmin.GetMaxMetrics(DateTime.Today, DateTime.Today.AddDays(-1)))
            .Throws<ArgumentException>();
    }

    [Test]
    public async Task GetRacePredictions_Latest_And_Range()
    {
        var ct = TestContext.Current!.Execution.CancellationToken;

        var latest = await _garmin.GetLatestRacePredictions(ct);
        var daily = await _garmin.GetRacePredictions(DateTime.Today.AddDays(-7), DateTime.Today, "daily", ct);
        var monthly = await _garmin.GetRacePredictions(DateTime.Today.AddMonths(-3), DateTime.Today, "monthly", ct);

        await Assert.That(latest).IsNotNull();
        await Assert.That(daily).IsNotNull();
        await Assert.That(monthly).IsNotNull();
    }

    [Test]
    public async Task GetRacePredictions_UnknownAggregation_Throws()
    {
        await Assert.That(async () => await _garmin.GetRacePredictions(DateTime.Today.AddDays(-7), DateTime.Today, "weekly"))
            .Throws<ArgumentException>();
    }

    [Test]
    public async Task GetLactateThreshold_And_CyclingFtp_NotNull()
    {
        var ct = TestContext.Current!.Execution.CancellationToken;

        await Assert.That(await _garmin.GetLactateThreshold(ct)).IsNotNull();
        await Assert.That(await _garmin.GetCyclingFtp(ct)).IsNotNull();
    }

    [Test]
    public async Task GetFloors_NotNull()
    {
        var floors = await _garmin.GetFloors(DateTime.Today.AddDays(-1), TestContext.Current!.Execution.CancellationToken);

        await Assert.That(floors).IsNotNull();
    }

    [Test]
    public async Task GetActivitiesCount_NotLessThanListed()
    {
        var ct = TestContext.Current!.Execution.CancellationToken;

        var count = await _garmin.GetActivitiesCount(ct);
        var activities = await _lazyActivities.Value;

        await Assert.That(count.TotalCount).IsGreaterThanOrEqualTo(activities.Length);
    }

    [Test]
    public async Task GetActivityTypes_IncludeRunning()
    {
        var types = await _garmin.GetActivityTypes(TestContext.Current!.Execution.CancellationToken);

        await Assert.That(types.Any(t => t.TypeKey == "running")).IsTrue();
    }

    [Test]
    public async Task GetActivityPowerAndTypedSplits_NotNull()
    {
        var ct = TestContext.Current!.Execution.CancellationToken;
        var activity = (await _lazyActivities.Value)[0];

        var power = await _garmin.GetActivityPowerInTimezones(activity.ActivityId, ct);
        var splits = await _garmin.GetActivityTypedSplits(activity.ActivityId, ct);

        await Assert.That(power).IsNotNull();
        await Assert.That(splits.ActivityId).IsEqualTo(activity.ActivityId);
    }

    [Test]
    public async Task GetDailyWeighIns_ForDay()
    {
        var weighIns = await _garmin.GetDailyWeighIns(DateTime.Today, TestContext.Current!.Execution.CancellationToken);

        await Assert.That(weighIns.StartDate).IsEqualTo(DateOnly.FromDateTime(DateTime.Today));
    }

    [Test]
    public async Task GetGearStats_ForUserGear()
    {
        var ct = TestContext.Current!.Execution.CancellationToken;
        var activity = (await _lazyActivities.Value)[0];
        var gears = await _garmin.GetUserGears(activity.OwnerId, ct);
        if (gears is not { Length: > 0 })
        {
            Skip.Test("No gear on this account");
        }

        var stats = await _garmin.GetGearStats(gears[0].Uuid, ct);

        await Assert.That(stats.Uuid).IsEqualTo(gears[0].Uuid);
    }

    [Test]
    public async Task GetPersonalInformation_HasBiometricProfile()
    {
        var info = await _garmin.GetPersonalInformation(TestContext.Current!.Execution.CancellationToken);

        await Assert.That(info.BiometricProfile).IsNotNull();
    }

    [Test]
    public async Task GetPrimaryTrainingDevice_NotNull()
    {
        var device = await _garmin.GetPrimaryTrainingDevice(TestContext.Current!.Execution.CancellationToken);

        await Assert.That(device).IsNotNull();
    }
}