using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Garmin.Connect.Models;
using Garmin.Connect.Parameters;

namespace Garmin.Connect;

public interface IGarminConnectClient
{
    /// <summary>
    /// Fetch owner social profile
    /// </summary>
    Task<GarminSocialProfile> GetSocialProfile(CancellationToken cancellationToken = default);

    /// <summary>
    /// Fetch user settings
    /// </summary>
    Task<GarminUserSettings> GetUserSettings(CancellationToken cancellationToken = default);

    /// <summary>
    /// Fetch available activity data
    /// </summary>
    Task<GarminStats> GetUserSummary(DateTime date, CancellationToken cancellationToken = default);

    /// <summary>
    /// Fetch available sleep data
    /// </summary>
    Task<GarminSleepData> GetWellnessSleepData(DateTime date, CancellationToken cancellationToken = default);

    /// <summary>
    /// Fetch available heart rates data
    /// </summary>
    Task<GarminHr> GetWellnessHeartRates(DateTime date, CancellationToken cancellationToken = default);

    /// <summary>
    /// Fetch available steps data
    /// </summary>
    Task<GarminStepsData[]> GetWellnessStepsData(DateTime date, CancellationToken cancellationToken = default);

    /// <summary>
    /// Fetch hrv summary data between specific dates, at most 367 days counting both ends
    /// </summary>
    Task<GarminReportHrvStatus> GetReportHrvStatus(DateTime startDate, DateTime endDate,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Fetch available hydration data
    /// </summary>
    Task<GarminHydrationData> GetHydrationData(DateTime date, CancellationToken cancellationToken = default);

    /// <summary>
    /// Fetch available body composition data (only for date)
    /// </summary>
    Task<GarminBodyComposition> GetBodyComposition(DateTime startDate, DateTime endDate,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Fetch daily body battery data between specific dates. Ranges over 31 days are fetched in several requests
    /// </summary>
    Task<GarminBodyBatteryData[]> GetWelnessBodyBatteryData(DateTime startDate, DateTime endDate,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Fetch resting heart rate data between specific dates
    /// </summary>
    Task<GarminRestingHeartRate> GetRestingHeartRate(DateTime startDate, DateTime endDate,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Fetch calories data between specific dates. Ranges over 28 days are fetched in several requests
    /// </summary>
    Task<GarminCaloriesDaily[]> GetCaloriesDaily(DateTime startDate, DateTime endDate,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Fetch weekly steps aggregates ending on the given date, for 1 to 52 weeks
    /// </summary>
    Task<GarminWeeklySteps[]> GetWeeklySteps(DateTime endDate, int weeks = 52,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Fetch weekly stress aggregates ending on the given date, for 1 to 52 weeks
    /// </summary>
    Task<GarminWeeklyStress[]> GetWeeklyStress(DateTime endDate, int weeks = 52,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Fetch weekly intensity minutes aggregates between specific dates, at most 366 days counting both ends
    /// </summary>
    Task<GarminWeeklyIntensityMinutes[]> GetWeeklyIntensityMinutes(DateTime startDate, DateTime endDate,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Fetch available respiration data
    /// </summary>
    Task<GarminRespirationData> GetRespirationData(DateTime date, CancellationToken cancellationToken = default);

    /// <summary>
    /// Fetch available SpO2 (blood oxygen) data
    /// </summary>
    Task<GarminSpo2Data> GetSpo2Data(DateTime date, CancellationToken cancellationToken = default);

    /// <summary>
    /// Fetch available intensity minutes data
    /// </summary>
    Task<GarminIntensityMinutesData> GetIntensityMinutesData(DateTime date,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Fetch all-day stress and body battery data
    /// </summary>
    Task<GarminAllDayStress> GetAllDayStress(DateTime date, CancellationToken cancellationToken = default);

    /// <summary>
    /// Fetch all-day events (naps, HRV events, etc.)
    /// </summary>
    Task<GarminAllDayEvent[]> GetAllDayEvents(DateTime date, CancellationToken cancellationToken = default);

    /// <summary>
    /// Fetch fitness age data
    /// </summary>
    Task<GarminFitnessAge> GetFitnessAge(DateTime date, CancellationToken cancellationToken = default);

    /// <summary>
    /// Fetch heart rate zones for all sports
    /// </summary>
    Task<GarminHeartRateZone[]> GetHeartRateZones(CancellationToken cancellationToken = default);

    /// <summary>
    /// Fetch power zones for all sports
    /// </summary>
    Task<GarminPowerZone[]> GetPowerZones(CancellationToken cancellationToken = default);

    /// <summary>
    /// Fetch power zones for a specific sport
    /// (possible values: cycling, running, ...)
    /// </summary>
    Task<GarminPowerZone> GetPowerZonesForSport(string sport, CancellationToken cancellationToken = default);

    /// <summary>
    /// Fetch personal records by owner display name
    /// </summary>
    Task<GarminPersonalRecord[]> GetPersonalRecord(string ownerDisplayName,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Fetch device last used
    /// </summary>
    Task<GarminDeviceLastUsed> GetDeviceLastUsed(CancellationToken cancellationToken = default);

    /// <summary>
    /// Fetch device settings for current device
    /// </summary>
    Task<GarminDeviceSettings> GetDeviceSettings(long deviceId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Fetch available devices for the current account
    /// </summary>
    Task<GarminDevice[]> GetDevices(CancellationToken cancellationToken = default);

    /// <summary>
    /// Get messages for device
    /// </summary>
    Task<GarminDeviceMessages> GetDeviceMessages(CancellationToken cancellationToken = default);

    /// <summary>
    /// Fetch activity split summaries
    /// </summary>
    Task<GarminSplitSummary> GetActivitySplitSummaries(long activityId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Fetch activity details
    /// </summary>
    Task<GarminActivityDetails> GetActivityDetails(long activityId, int maxChartSize = 2000,
        int maxPolylineSize = 4000, CancellationToken cancellationToken = default);

    /// <summary>
    /// Fetch an activity's summary, type, event type and metadata by its id
    /// </summary>
    Task<GarminActivitySummary> GetActivity(long activityId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Fetch an activity's summary. Despite the name it never returned exercise sets
    /// </summary>
    [Obsolete("Returns the activity summary, not exercise sets. Use GetActivity.")]
    Task<GarminExerciseSets> GetActivityExerciseSets(long activityId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Fetch activity weather
    /// </summary>
    Task<GarminActivityWeather> GetActivityWeather(long activityId, CancellationToken cancellationToken = default);

    /// <summary>
    ///  Fetch activity splits
    /// </summary>
    Task<GarminActivitySplits> GetActivitySplits(long activityId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Fetch activity HR in timezones
    /// </summary>
    Task<GarminHrTimeInZones[]>
        GetActivityHrInTimezones(long activityId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Downloads activity in requested format and returns the raw bytes. For
    /// "Original" will return the zip file content, up to user to extract it.
    /// "CSV" will return a csv of the splits.
    /// </summary>
    Task<byte[]> DownloadActivity(long activityId, ActivityDownloadFormat format = ActivityDownloadFormat.TCX,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Fetch available activities
    /// </summary>
    Task<GarminActivity[]> GetActivities(int start, int limit, CancellationToken cancellationToken = default);

    /// <summary>
    /// Fetch available activities between specific dates
    /// </summary>
    /// <param name="startDate">Start date of range when activities were</param>
    /// <param name="endDate">End date of range when activities were</param>
    /// <param name="activityType">
    /// (Optional) Type of activity you are searching
    /// Possible values are [cycling, running, swimming, multi_sport, fitness_equipment, hiking, walking, other]
    /// </param>
    /// <param name="cancellationToken"></param>
    Task<GarminActivity[]> GetActivitiesByDate(DateTime startDate, DateTime endDate, string activityType = "",
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Fetch gear types.
    /// </summary>
    Task<GarminGearType[]> GetGearTypes(CancellationToken cancellationToken = default);

    /// <summary>
    /// Fetch user gears.
    /// </summary>
    Task<GarminGear[]> GetUserGears(long userId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Fetch activity gears.
    /// </summary>
    Task<GarminGear[]> GetActivityGears(long activityId, CancellationToken cancellationToken = default);

    /// <summary>
    /// [Experimental] Sets user's weight in grams.
    /// </summary>
    [Obsolete("Use AddWeight(GarminWeight weight)")]
    Task SetUserWeight(double weight, CancellationToken cancellationToken = default);

    /// <summary>
    /// [Experimental] Sets user's sleep and wake times.
    /// Null values set default time.
    /// </summary>
    Task SetUserSleepTimes(long? sleepTime, long? wakeTime, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates activity with new values. Only non-null values will be updated.
    /// </summary>
    Task UpdateActivity(GarminUpdateActivity activity, CancellationToken cancellationToken = default);

    /// <summary>
    /// Adds image to activity.
    /// </summary>
    Task<ActivityImage> AddImageToActivity(long activityId, Stream imageStream, string filename, CancellationToken cancellationToken = default);

    /// <summary>
    /// Removes image from activity.
    /// </summary>
    Task RemoveImageFromActivity(long activityId, string imageId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Unlinks gear from activity.
    /// </summary>
    Task<GarminGear> UnlinkActivityGear(long activityId, string gearUid, CancellationToken cancellationToken = default);

    /// <summary>
    /// Links gear to activity.
    /// </summary>
    Task<GarminGear> LinkActivityGear(long activityId, string gearUid, CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes activity.
    /// </summary>
    Task DeleteActivity(long activityId, CancellationToken cancellationToken = default);

    /// <summary>
    /// [Experimental] Update workout from exists.
    /// </summary>
    Task UpdateWorkout(GarminWorkout workout, CancellationToken cancellationToken = default);

    /// <summary>
    /// Fetch specific workout by id
    /// </summary>
    Task<GarminWorkout> GetWorkout(long workoutId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Fetch available workouts by parameters
    /// </summary>
    Task<GarminWorkout[]> GetWorkouts(WorkoutsParameters parameters, CancellationToken cancellationToken = default);

    /// <summary>
    /// Fetch available workout types
    /// (used for changing workout)
    /// </summary>
    Task<GarminWorkoutTypes> GetWorkoutTypes(CancellationToken cancellationToken = default);

    /// <summary>
    /// [Experimental] Send workout to devices or sync command to Garmin Connect App
    /// </summary>
    Task SendWorkoutToDevices(long workoutId, long[] deviceIds, CancellationToken cancellationToken = default);

    /// <summary>
    /// Schedule workout for specific date
    /// </summary>
    Task ScheduleWorkout(long workoutId, DateOnly date, CancellationToken cancellationToken = default);

    /// <summary>
    /// Remove scheduled workout by calendar id
    /// </summary>
    Task RemoveScheduledWorkout(long calendarId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Fetch calendar by year
    /// </summary>
    Task<GarminCalendarYear> GetCalendarByYear(int year, CancellationToken cancellationToken = default);

    /// <summary>
    /// Fetch calendar by month
    /// </summary>
    Task<GarminCalendarMonth> GetCalendarByMonth(int year, GarminMonth month,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Fetch calendar by week
    /// </summary>
    /// <param name="dateOnly">Any date from this week</param>
    /// <param name="cancellationToken"></param>
    Task<GarminCalendarWeek> GetCalendarByWeek(DateOnly dateOnly, CancellationToken cancellationToken = default);

    /// <summary>
    /// Fetch blood pressure daily data
    /// </summary>
    /// <param name="date">Date</param>
    /// <param name="cancellationToken"></param>
    Task<GarminBloodPressureDaily> GetBloodPressureDaily(DateTime date, CancellationToken cancellationToken = default);

    /// <summary>
    /// Fetch blood pressure range data
    /// <param name="startDate">Date start</param>
    /// <param name="endDate">Date end</param>
    /// <param name="cancellationToken"></param>
    Task<GarminBloodPressureMeasurement[]> GetBloodPressureRange(DateTime startDate, DateTime endDate,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Add blood pressure data
    /// </summary>
    /// <param name="bloodPressureData">Blood pressure data</param>
    /// <param name="cancellationToken"></param>
    Task<bool> AddBloodPressure(GarminBloodPressure bloodPressureData, CancellationToken cancellationToken = default);

    /// <summary>
    /// Remove blood pressure data
    /// </summary>
    /// <param name="bloodPressureIdentifier">Blood pressure identifier</param>
    /// <param name="cancellationToken"></param>
    Task RemoveBloodPressure(GarminBloodPressureIdentifier bloodPressureIdentifier, CancellationToken cancellationToken = default);

    /// <summary>
    /// Get weight range data
    /// <param name="startDate">Date start</param>
    /// <param name="endDate">Date end</param>
    /// <param name="cancellationToken"></param>
    Task<GarminWeightRange> GetWeightRange(DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default);

    /// <summary>
    /// Add weight data
    /// </summary>
    /// <param name="weightData">Weight data</param>
    /// <param name="cancellationToken"></param>
    Task<bool> AddWeight(GarminWeight weightData, CancellationToken cancellationToken = default);

    /// <summary>
    /// Remove weight data
    /// </summary>
    /// <param name="weightIdentifier">Weight identifier</param>
    /// <param name="cancellationToken"></param>
    Task RemoveWeight(GarminWeightIdentifier weightIdentifier, CancellationToken cancellationToken = default);

    /// <summary>
    /// Upload file to Garmin Connect from file path
    /// </summary>
    /// <param name="filepath">Full file path on your machine</param>
    /// <param name="cancellationToken"></param>
    Task UploadFile(string filepath, CancellationToken cancellationToken = default);

    /// <summary>
    /// Upload file to Garmin Connect from stream
    /// </summary>
    /// <param name="filename">File name with extension</param>
    /// <param name="stream">Stream with file content</param>
    /// <param name="cancellationToken"></param>
    Task UploadFile(string filename, Stream stream, CancellationToken cancellationToken = default);

    /// <summary>
    /// Fetch every badge the user has earned
    /// </summary>
    Task<GarminBadge[]> GetEarnedBadges(CancellationToken cancellationToken = default);

    /// <summary>
    /// Fetch badges the user can still earn, including exclusive ones
    /// </summary>
    Task<GarminBadge[]> GetAvailableBadges(CancellationToken cancellationToken = default);

    /// <summary>
    /// Fetch badges the user has started but not finished, and repeatable badges not yet at their limit
    /// </summary>
    Task<GarminBadge[]> GetInProgressBadges(CancellationToken cancellationToken = default);

    /// <summary>
    /// Fetch the most recently earned badges
    /// </summary>
    Task<GarminBadge[]> GetLatestEarnedBadges(int limit = 5, CancellationToken cancellationToken = default);

    /// <summary>
    /// Fetch one badge with its related badges
    /// </summary>
    Task<GarminBadge> GetBadgeDetail(long badgeId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Fetch the lookup tables that name badge types, categories, difficulties and units
    /// </summary>
    Task<GarminBadgeAttributes> GetBadgeAttributes(CancellationToken cancellationToken = default);

    /// <summary>
    /// Fetch badges earned by an activity
    /// </summary>
    Task<GarminBadge[]> GetBadgesForActivity(long activityId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Fetch badges earned on a day
    /// </summary>
    Task<GarminBadge[]> GetBadgesForDay(DateTime date, CancellationToken cancellationToken = default);

    /// <summary>
    /// Fetch past challenges between connections. Pages start at 0
    /// </summary>
    Task<GarminAdHocChallenge[]> GetAdHocChallenges(int start = 0, int limit = 20,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Fetch running challenges between connections
    /// </summary>
    Task<GarminAdHocChallenge[]> GetActiveAdHocChallenges(CancellationToken cancellationToken = default);

    /// <summary>
    /// Fetch completed badge challenges. Pages start at 1
    /// </summary>
    Task<GarminBadgeChallenge[]> GetCompletedBadgeChallenges(int start = 1, int limit = 20,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Fetch badge challenges the user can join. Pages start at 1
    /// </summary>
    Task<GarminBadgeChallenge[]> GetAvailableBadgeChallenges(int start = 1, int limit = 20,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Fetch joined badge challenges that are not completed. Pages start at 1
    /// </summary>
    Task<GarminBadgeChallenge[]> GetNonCompletedBadgeChallenges(int start = 1, int limit = 20,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Fetch virtual challenges in progress, such as a climb. Pages start at 1
    /// </summary>
    Task<GarminBadgeChallenge[]> GetInProgressVirtualChallenges(int start = 1, int limit = 20,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Fetch virtual challenges the user can start. Pages start at 1
    /// </summary>
    Task<GarminBadgeChallenge[]> GetAvailableVirtualChallenges(int start = 1, int limit = 100,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Fetch completed virtual challenges, newest first. Pages start at 1
    /// </summary>
    Task<GarminBadgeChallenge[]> GetCompletedVirtualChallenges(int start = 1, int limit = 100,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Fetch one badge challenge by its uuid
    /// </summary>
    Task<GarminBadgeChallenge> GetBadgeChallenge(string challengeUuid, CancellationToken cancellationToken = default);

    /// <summary>
    /// Fetch every activity goal with a status of active, future or past
    /// </summary>
    Task<GarminGoal[]> GetGoals(string status = "active", CancellationToken cancellationToken = default);

    /// <summary>
    /// Fetch the daily steps goal on a day
    /// </summary>
    Task<GarminWellnessGoal> GetStepsGoal(DateTime date, CancellationToken cancellationToken = default);

    /// <summary>
    /// Fetch the daily pushes goal on a day, for wheelchair users
    /// </summary>
    Task<GarminWellnessGoal> GetPushesGoal(DateTime date, CancellationToken cancellationToken = default);

    /// <summary>
    /// Fetch the goal values in effect on a day
    /// </summary>
    Task<GarminEffectiveGoal[]> GetEffectiveGoals(DateTime date, CancellationToken cancellationToken = default);

    /// <summary>
    /// Fetch the value of one goal type in effect on a day, such as STEPS or FLOORS_CLIMBED
    /// </summary>
    Task<GarminEffectiveGoal> GetEffectiveGoal(string goalType, DateTime date,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Fetch the wellness goals set in Garmin Connect
    /// </summary>
    Task<GarminUserGoal[]> GetUserGoals(CancellationToken cancellationToken = default);

    /// <summary>
    /// Fetch one wellness goal by type, such as STEPS, for a DAILY or SEVEN_DAYS period
    /// </summary>
    Task<GarminUserGoal> GetUserGoal(string goalType, string trackingPeriod = "DAILY",
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Fetch the weight goals in effect between specific dates
    /// </summary>
    Task<GarminWeightGoal> GetWeightGoal(DateTime startDate, DateTime endDate,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Fetch personal records waiting to be accepted
    /// </summary>
    Task<GarminPersonalRecord[]> GetPersonalRecordCandidates(CancellationToken cancellationToken = default);

    /// <summary>
    /// Fetch the kinds of personal records and whether each is shown
    /// </summary>
    Task<GarminPersonalRecordType[]> GetPersonalRecordTypes(CancellationToken cancellationToken = default);

    /// <summary>
    /// Fetch personal records set by an activity
    /// </summary>
    Task<GarminPersonalRecord[]> GetPersonalRecordsForActivity(long activityId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Fetch personal record candidates from an activity
    /// </summary>
    Task<GarminPersonalRecord[]> GetPersonalRecordCandidatesForActivity(long activityId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Fetch training readiness snapshots on a day. Empty when the device does not support it
    /// </summary>
    Task<GarminTrainingReadiness[]> GetTrainingReadiness(DateTime date, CancellationToken cancellationToken = default);

    /// <summary>
    /// Fetch training status, training load balance and the latest VO2 max on a day
    /// </summary>
    Task<GarminTrainingStatus> GetTrainingStatus(DateTime date, CancellationToken cancellationToken = default);

    /// <summary>
    /// Fetch VO2 max and heat and altitude acclimation for each day between specific dates
    /// </summary>
    Task<GarminMaxMetrics[]> GetMaxMetrics(DateTime startDate, DateTime endDate,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Fetch the latest predicted 5K, 10K, half marathon and marathon times
    /// </summary>
    Task<GarminRacePrediction> GetLatestRacePredictions(CancellationToken cancellationToken = default);

    /// <summary>
    /// Fetch predicted race times between specific dates, per day or per month
    /// </summary>
    Task<GarminRacePrediction[]> GetRacePredictions(DateTime startDate, DateTime endDate,
        string aggregation = "daily", CancellationToken cancellationToken = default);

    /// <summary>
    /// Fetch the latest lactate threshold speed and heart rate
    /// </summary>
    Task<GarminLactateThreshold[]> GetLactateThreshold(CancellationToken cancellationToken = default);

    /// <summary>
    /// Fetch the latest cycling functional threshold power
    /// </summary>
    Task<GarminFunctionalThresholdPower> GetCyclingFtp(CancellationToken cancellationToken = default);

    /// <summary>
    /// Fetch floors climbed and descended through a day
    /// </summary>
    Task<GarminFloorsData> GetFloors(DateTime date, CancellationToken cancellationToken = default);

    /// <summary>
    /// Fetch how many activities the user has
    /// </summary>
    Task<GarminActivitiesCount> GetActivitiesCount(CancellationToken cancellationToken = default);

    /// <summary>
    /// Fetch every activity type Garmin knows
    /// </summary>
    Task<ActivityTypeDto[]> GetActivityTypes(CancellationToken cancellationToken = default);

    /// <summary>
    /// Fetch time spent in each power zone during an activity
    /// </summary>
    Task<GarminHrTimeInZones[]> GetActivityPowerInTimezones(long activityId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Fetch an activity's splits by kind, such as its run and walk parts
    /// </summary>
    Task<GarminActivityTypedSplits> GetActivityTypedSplits(long activityId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Fetch every weigh-in on a day
    /// </summary>
    Task<GarminDailyWeighIns> GetDailyWeighIns(DateTime date, CancellationToken cancellationToken = default);

    /// <summary>
    /// Fetch total distance and activity count for a gear by its uuid
    /// </summary>
    Task<GarminGearStats> GetGearStats(string gearUuid, CancellationToken cancellationToken = default);

    /// <summary>
    /// Fetch the user's personal information and biometric profile
    /// </summary>
    Task<GarminPersonalInformation> GetPersonalInformation(CancellationToken cancellationToken = default);

    /// <summary>
    /// Fetch the primary training device and the devices that could take its place
    /// </summary>
    Task<GarminPrimaryTrainingDevice> GetPrimaryTrainingDevice(CancellationToken cancellationToken = default);
}