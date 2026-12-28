using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Garmin.Connect.Models;
using Garmin.Connect.Parameters;

namespace Garmin.Connect;

public partial class GarminConnectClient : IGarminConnectClient
{
    private readonly GarminConnectContext _context;

    private const string UserProfileUrl = "/userprofile-service/socialProfile";
    private const string UserSettingsUrl = "/userprofile-service/userprofile/user-settings";
    private const string PersonalInformationUrl = "/userprofile-service/userprofile/personal-information/";
    private const string UserSummaryUrl = "/usersummary-service/usersummary/daily/";
    private const string UserSummaryHydrationDataUrl = "/usersummary-service/usersummary/hydration/daily/";
    private const string UserSummaryChartUrl = "/wellness-service/wellness/dailySummaryChart/";
    private const string HeartRatesUrl = "/wellness-service/wellness/dailyHeartRate/";
    private const string SleepDataUrl = "/wellness-service/wellness/dailySleepData/";
    private const string WeightUrl = "/weight-service/weight";
    private const string BodyCompositionUrl = "/weight-service/weight/daterangesnapshot";
    private const string ActivitiesUrl = "/activitylist-service/activities/search/activities";
    private const string ActivitiesCountUrl = "/activitylist-service/activities/count";
    private const string ActivityUrl = "/activity-service/activity/";
    private const string PersonalRecordUrl = "/personalrecord-service/personalrecord/";
    private const string TcxDownloadUrl = "/download-service/export/tcx/activity/";
    private const string GpxDownloadUrl = "/download-service/export/gpx/activity/";
    private const string KmlDownloadUrl = "/download-service/export/kml/activity/";
    private const string FitDownloadUrl = "/download-service/files/activity/";
    private const string CsvDownloadUrl = "/download-service/export/csv/activity/";
    private const string DeviceListUrl = "/device-service/deviceregistration/devices";
    private const string DeviceServiceUrl = "/device-service/deviceservice/";
    private const string DeviceMessageUrl = "/device-service/devicemessage/messages";
    private const string PrimaryTrainingDeviceUrl = "/web-gateway/device-info/primary-training-device";
    private const string GearUrl = "/gear-service/gear/";
    private const string WorkoutUrl = "/workout-service/workout/";
    private const string WorkoutScheduleUrl = "/workout-service/schedule/";
    private const string WorkoutsUrl = "/workout-service/workouts";
    private const string ReportHrvStatusUrl = "/hrv-service/hrv/daily/";
    private const string RestingHeartRateUrl = "/userstats-service/wellness/daily/";
    private const string CaloriesDailyUrl = "/usersummary-service/stats/calories/daily/";
    private const string WeeklyStepsUrl = "/usersummary-service/stats/steps/weekly/";
    private const string WeeklyStressUrl = "/usersummary-service/stats/stress/weekly/";
    private const string WeeklyIntensityMinutesUrl = "/usersummary-service/stats/im/weekly/";
    private const string RespirationDailyUrl = "/wellness-service/wellness/daily/respiration/";
    private const string Spo2DailyUrl = "/wellness-service/wellness/daily/spo2/";
    private const string IntensityMinutesDailyUrl = "/wellness-service/wellness/daily/im/";
    private const string AllDayStressUrl = "/wellness-service/wellness/dailyStress/";
    private const string AllDayEventsUrl = "/wellness-service/wellness/dailyEvents";
    private const string FloorsChartUrl = "/wellness-service/wellness/floorsChartData/daily/";
    private const string FitnessAgeUrl = "/fitnessage-service/fitnessage/";
    private const string HeartRateZonesUrl = "/biometric-service/heartRateZones";
    private const string PowerZonesUrl = "/biometric-service/powerZones";
    private const string CalendarYearUrl = "/calendar-service/year/";
    private const string BodyBatteryUrl = "/wellness-service/wellness/bodyBattery/reports/daily/";
    private const string BloodPressureUrl = "/bloodpressure-service/bloodpressure";
    private const string UploadUrl = "/upload-service/upload";

    public GarminConnectClient(GarminConnectContext context)
    {
        _context = context;
    }

    #region Activities

    public Task<GarminActivity[]> GetActivities(int start, int limit, CancellationToken cancellationToken = default)
    {
        var activitiesUrl = $"{ActivitiesUrl}?start={start}&limit={limit}";

        return _context.GetAndDeserialize<GarminActivity[]>(activitiesUrl, cancellationToken);
    }

    public async Task<GarminActivity[]> GetActivitiesByDate(DateTime startDate, DateTime endDate,
        string activityType, CancellationToken cancellationToken = default)
    {
        EnsureDateRange(startDate, endDate);

        var start = 0;
        // mimicking the behavior of the web interface that fetches 20 activities at a time
        // and automatically loads more on scroll
        const int limit = 20;

        var activitySlug = string.IsNullOrEmpty(activityType) ? "" : "&activityType=" + activityType;

        var result = new List<GarminActivity>();

        while (true)
        {
            var activitiesUrl =
                $"{ActivitiesUrl}?startDate={startDate:yyyy-MM-dd}&endDate={endDate:yyyy-MM-dd}&start={start}&limit={limit}{activitySlug}";

            var activities = await _context.GetAndDeserialize<GarminActivity[]>(activitiesUrl, cancellationToken);

            // null on 204 No Content
            if (activities is null || activities.Length == 0)
            {
                break;
            }

            result.AddRange(activities);
            start += limit;

            // a short page is the last page — guards against an API that ignores `start`
            if (activities.Length < limit)
            {
                break;
            }
        }

        return result.ToArray();
    }

    public Task<GarminActivitySummary> GetActivity(long activityId, CancellationToken cancellationToken = default)
    {
        EnsurePositive(activityId, nameof(activityId));

        return _context.GetAndDeserialize<GarminActivitySummary>($"{ActivityUrl}{activityId}", cancellationToken);
    }

    [Obsolete("Returns the activity summary, not exercise sets. Use GetActivity.")]
    public Task<GarminExerciseSets> GetActivityExerciseSets(long activityId, CancellationToken cancellationToken = default)
    {
        return _context.GetAndDeserialize<GarminExerciseSets>($"{ActivityUrl}{activityId}", cancellationToken);
    }

    public Task<GarminActivitySplits> GetActivitySplits(long activityId, CancellationToken cancellationToken = default)
    {
        var splitsUrl = $"{ActivityUrl}{activityId}/splits";

        return _context.GetAndDeserialize<GarminActivitySplits>(splitsUrl, cancellationToken);
    }

    public Task<GarminSplitSummary> GetActivitySplitSummaries(long activityId,
        CancellationToken cancellationToken = default)
    {
        var splitSummariesUrl = $"{ActivityUrl}{activityId}/split_summaries";

        return _context.GetAndDeserialize<GarminSplitSummary>(splitSummariesUrl, cancellationToken);
    }

    public Task<GarminActivityWeather> GetActivityWeather(long activityId,
        CancellationToken cancellationToken = default)
    {
        var activityWeatherUrl = $"{ActivityUrl}{activityId}/weather";

        return _context.GetAndDeserialize<GarminActivityWeather>(activityWeatherUrl, cancellationToken);
    }

    public Task<GarminActivityTypedSplits> GetActivityTypedSplits(long activityId,
        CancellationToken cancellationToken = default)
    {
        EnsurePositive(activityId, nameof(activityId));

        return _context.GetAndDeserialize<GarminActivityTypedSplits>($"{ActivityUrl}{activityId}/typedsplits", cancellationToken);
    }

    public Task<GarminHrTimeInZones[]> GetActivityPowerInTimezones(long activityId,
        CancellationToken cancellationToken = default)
    {
        EnsurePositive(activityId, nameof(activityId));

        return _context.GetAndDeserialize<GarminHrTimeInZones[]>($"{ActivityUrl}{activityId}/powerTimeInZones", cancellationToken);
    }

    public Task<GarminActivitiesCount> GetActivitiesCount(CancellationToken cancellationToken = default)
    {
        return _context.GetAndDeserialize<GarminActivitiesCount>(ActivitiesCountUrl, cancellationToken);
    }

    public Task<ActivityTypeDto[]> GetActivityTypes(CancellationToken cancellationToken = default)
    {
        return _context.GetAndDeserialize<ActivityTypeDto[]>($"{ActivityUrl}activityTypes", cancellationToken);
    }

    public Task<GarminHrTimeInZones[]> GetActivityHrInTimezones(long activityId,
        CancellationToken cancellationToken = default)
    {
        var activityHrTimezoneUrl = $"{ActivityUrl}{activityId}/hrTimeInZones";

        return _context.GetAndDeserialize<GarminHrTimeInZones[]>(activityHrTimezoneUrl, cancellationToken);
    }

    public Task<GarminActivityDetails> GetActivityDetails(long activityId, int maxChartSize,
        int maxPolylineSize = 4000, CancellationToken cancellationToken = default)
    {
        var queryParams = $"maxChartSize={maxChartSize}&maxPolylineSize={maxPolylineSize}";
        var detailsUrl = $"{ActivityUrl}{activityId}/details?{queryParams}";

        return _context.GetAndDeserialize<GarminActivityDetails>(detailsUrl, cancellationToken);
    }

    public async Task<byte[]> DownloadActivity(long activityId, ActivityDownloadFormat format,
        CancellationToken cancellationToken = default)
    {
        var url = format switch
        {
            ActivityDownloadFormat.ORIGINAL => $"{FitDownloadUrl}{activityId}",
            ActivityDownloadFormat.TCX => $"{TcxDownloadUrl}{activityId}",
            ActivityDownloadFormat.GPX => $"{GpxDownloadUrl}{activityId}",
            ActivityDownloadFormat.KML => $"{KmlDownloadUrl}{activityId}",
            ActivityDownloadFormat.CSV => $"{CsvDownloadUrl}{activityId}",
            _ => throw new ArgumentException($"Unexpected value {format} for dl_fmt")
        };

        using var response = await _context.MakeHttpGet(url, cancellationToken: cancellationToken);

        return await response.Content.ReadAsByteArrayAsync(cancellationToken);
    }

    #endregion

    #region Calendar

    public Task<GarminCalendarYear> GetCalendarByYear(int year, CancellationToken cancellationToken = default)
    {
        var calendarUrl = $"{CalendarYearUrl}{year}";

        return _context.GetAndDeserialize<GarminCalendarYear>(calendarUrl, cancellationToken);
    }

    public Task<GarminCalendarMonth> GetCalendarByMonth(int year, GarminMonth month,
        CancellationToken cancellationToken = default)
    {
        var calendarUrl = $"{CalendarYearUrl}{year}/month/{month.GetHashCode()}";

        return _context.GetAndDeserialize<GarminCalendarMonth>(calendarUrl, cancellationToken);
    }

    public Task<GarminCalendarWeek> GetCalendarByWeek(DateOnly dateOnly, CancellationToken cancellationToken = default)
    {
        var calendarUrl = $"{CalendarYearUrl}{dateOnly.Year}/month/{dateOnly.Month - 1}/day/{dateOnly.Day}/start/1";

        return _context.GetAndDeserialize<GarminCalendarWeek>(calendarUrl, cancellationToken);
    }

    #endregion

    #region Device

    public Task<GarminDevice[]> GetDevices(CancellationToken cancellationToken = default)
    {
        return _context.GetAndDeserialize<GarminDevice[]>(DeviceListUrl, cancellationToken);
    }

    public Task<GarminDeviceSettings> GetDeviceSettings(long deviceId, CancellationToken cancellationToken = default)
    {
        var devicesUrl = $"{DeviceServiceUrl}device-info/settings/{deviceId}";

        return _context.GetAndDeserialize<GarminDeviceSettings>(devicesUrl, cancellationToken);
    }

    public Task<GarminDeviceLastUsed> GetDeviceLastUsed(CancellationToken cancellationToken = default)
    {
        const string deviceLastUsedUrl = $"{DeviceServiceUrl}mylastused";

        return _context.GetAndDeserialize<GarminDeviceLastUsed>(deviceLastUsedUrl, cancellationToken);
    }

    public Task<GarminDeviceMessages> GetDeviceMessages(CancellationToken cancellationToken = default)
    {
        return _context.GetAndDeserialize<GarminDeviceMessages>(DeviceMessageUrl, cancellationToken);
    }

    public Task<GarminPrimaryTrainingDevice> GetPrimaryTrainingDevice(CancellationToken cancellationToken = default)
    {
        return _context.GetAndDeserialize<GarminPrimaryTrainingDevice>(PrimaryTrainingDeviceUrl, cancellationToken);
    }

    #endregion

    #region Gears

    public Task<GarminGearType[]> GetGearTypes(CancellationToken cancellationToken = default)
    {
        const string gearTypesUrl = $"{GearUrl}types";

        return _context.GetAndDeserialize<GarminGearType[]>(gearTypesUrl, cancellationToken);
    }

    public Task<GarminGear[]> GetUserGears(long userId, CancellationToken cancellationToken = default)
    {
        string userGearsUrl = $"{GearUrl}filterGear?userProfilePk={userId}";

        return _context.GetAndDeserialize<GarminGear[]>(userGearsUrl, cancellationToken);
    }

    public Task<GarminGear[]> GetActivityGears(long activityId, CancellationToken cancellationToken = default)
    {
        string activityGearsUrl = $"{GearUrl}filterGear?activityId={activityId}";

        return _context.GetAndDeserialize<GarminGear[]>(activityGearsUrl, cancellationToken);
    }

    public Task<GarminGearStats> GetGearStats(string gearUuid, CancellationToken cancellationToken = default)
    {
        EnsureProvided(gearUuid, nameof(gearUuid));

        return _context.GetAndDeserialize<GarminGearStats>($"{GearUrl}stats/{Uri.EscapeDataString(gearUuid)}", cancellationToken);
    }

    #endregion

    #region Owner

    public async Task<GarminSocialProfile> GetSocialProfile(CancellationToken cancellationToken = default)
    {
        if (_context.Profile is null)
        {
            _context.Profile = await _context.GetAndDeserialize<GarminSocialProfile>(UserProfileUrl, cancellationToken);
        }

        return _context.Profile;
    }

    public Task<GarminUserSettings> GetUserSettings(CancellationToken cancellationToken = default)
    {
        return _context.GetAndDeserialize<GarminUserSettings>(UserSettingsUrl, cancellationToken);
    }

    public async Task<GarminPersonalInformation> GetPersonalInformation(CancellationToken cancellationToken = default)
    {
        var displayName = await GetDisplayName(cancellationToken);

        return await _context.GetAndDeserialize<GarminPersonalInformation>(
            $"{PersonalInformationUrl}{displayName}?includeBiometric=true&includeVO2Max=true", cancellationToken);
    }

    public Task<GarminPersonalRecord[]> GetPersonalRecord(string ownerDisplayName,
        CancellationToken cancellationToken = default)
    {
        var personalRecordsUrl = $"{PersonalRecordUrl}prs/{ownerDisplayName}";

        return _context.GetAndDeserialize<GarminPersonalRecord[]>(personalRecordsUrl, cancellationToken);
    }

    #endregion

    #region Wellness

    public async Task<GarminStepsData[]> GetWellnessStepsData(DateTime date,
        CancellationToken cancellationToken = default)
    {
        var profile = await GetSocialProfile(cancellationToken)
            ?? throw new InvalidOperationException("Social profile could not be loaded.");

        return await _context.GetAndDeserialize<GarminStepsData[]>(
            $"{UserSummaryChartUrl}{profile.DisplayName}?date={date:yyyy-MM-dd}", cancellationToken);
    }

    public async Task<GarminStats> GetUserSummary(DateTime date, CancellationToken cancellationToken = default)
    {
        var profile = await GetSocialProfile(cancellationToken)
            ?? throw new InvalidOperationException("Social profile could not be loaded.");

        return await _context.GetAndDeserialize<GarminStats>(
            $"{UserSummaryUrl}{profile.DisplayName}?calendarDate={date:yyyy-MM-dd}", cancellationToken);
    }

    public async Task<GarminHr> GetWellnessHeartRates(DateTime date, CancellationToken cancellationToken = default)
    {
        var profile = await GetSocialProfile(cancellationToken)
            ?? throw new InvalidOperationException("Social profile could not be loaded.");

        return await _context.GetAndDeserialize<GarminHr>(
            $"{HeartRatesUrl}{profile.DisplayName}?date={date:yyyy-MM-dd}", cancellationToken);
    }

    public async Task<GarminSleepData> GetWellnessSleepData(DateTime date,
        CancellationToken cancellationToken = default)
    {
        var profile = await GetSocialProfile(cancellationToken)
            ?? throw new InvalidOperationException("Social profile could not be loaded.");

        return await _context.GetAndDeserialize<GarminSleepData>(
            $"{SleepDataUrl}{profile.DisplayName}?date={date:yyyy-MM-dd}", cancellationToken);
    }

    public Task<GarminBodyComposition> GetBodyComposition(DateTime startDate, DateTime endDate,
        CancellationToken cancellationToken = default)
    {
        EnsureDateRange(startDate, endDate);

        var bodyCompositionUrl =
            $"{BodyCompositionUrl}?startDate={startDate:yyyy-MM-dd}&endDate={endDate:yyyy-MM-dd}";

        return _context.GetAndDeserialize<GarminBodyComposition>(bodyCompositionUrl, cancellationToken);
    }

    public Task<GarminHydrationData> GetHydrationData(DateTime date, CancellationToken cancellationToken = default)
    {
        var hydrationUrl = $"{UserSummaryHydrationDataUrl}{date:yyyy-MM-dd}";

        return _context.GetAndDeserialize<GarminHydrationData>(hydrationUrl, cancellationToken);
    }

    public async Task<GarminRestingHeartRate> GetRestingHeartRate(DateTime startDate, DateTime endDate,
        CancellationToken cancellationToken = default)
    {
        EnsureDateRange(startDate, endDate);

        var profile = await GetSocialProfile(cancellationToken)
            ?? throw new InvalidOperationException("Social profile could not be loaded.");

        return await _context.GetAndDeserialize<GarminRestingHeartRate>(
            $"{RestingHeartRateUrl}{profile.DisplayName}?fromDate={startDate:yyyy-MM-dd}&untilDate={endDate:yyyy-MM-dd}&metricId=60",
            cancellationToken);
    }

    public Task<GarminCaloriesDaily[]> GetCaloriesDaily(DateTime startDate, DateTime endDate,
        CancellationToken cancellationToken = default)
    {
        EnsureDateRange(startDate, endDate);

        return GetInChunks(startDate, endDate, CaloriesDailyMaxDays, (start, end) =>
            _context.GetAndDeserialize<GarminCaloriesDaily[]>(
                $"{CaloriesDailyUrl}{start:yyyy-MM-dd}/{end:yyyy-MM-dd}", cancellationToken));
    }

    public Task<GarminWeeklySteps[]> GetWeeklySteps(DateTime endDate, int weeks = 52,
        CancellationToken cancellationToken = default)
    {
        EnsureWeeks(weeks);

        var weeklyStepsUrl = $"{WeeklyStepsUrl}{endDate:yyyy-MM-dd}/{weeks}";

        return _context.GetAndDeserialize<GarminWeeklySteps[]>(weeklyStepsUrl, cancellationToken);
    }

    public Task<GarminWeeklyStress[]> GetWeeklyStress(DateTime endDate, int weeks = 52,
        CancellationToken cancellationToken = default)
    {
        EnsureWeeks(weeks);

        var weeklyStressUrl = $"{WeeklyStressUrl}{endDate:yyyy-MM-dd}/{weeks}";

        return _context.GetAndDeserialize<GarminWeeklyStress[]>(weeklyStressUrl, cancellationToken);
    }

    public Task<GarminWeeklyIntensityMinutes[]> GetWeeklyIntensityMinutes(DateTime startDate, DateTime endDate,
        CancellationToken cancellationToken = default)
    {
        EnsureDateRange(startDate, endDate, WeeklyIntensityMinutesMaxDays);

        var weeklyIntensityMinutesUrl = $"{WeeklyIntensityMinutesUrl}{startDate:yyyy-MM-dd}/{endDate:yyyy-MM-dd}";

        return _context.GetAndDeserialize<GarminWeeklyIntensityMinutes[]>(weeklyIntensityMinutesUrl, cancellationToken);
    }

    public Task<GarminRespirationData> GetRespirationData(DateTime date, CancellationToken cancellationToken = default)
    {
        var respirationUrl = $"{RespirationDailyUrl}{date:yyyy-MM-dd}";

        return _context.GetAndDeserialize<GarminRespirationData>(respirationUrl, cancellationToken);
    }

    public Task<GarminSpo2Data> GetSpo2Data(DateTime date, CancellationToken cancellationToken = default)
    {
        var spo2Url = $"{Spo2DailyUrl}{date:yyyy-MM-dd}";

        return _context.GetAndDeserialize<GarminSpo2Data>(spo2Url, cancellationToken);
    }

    public Task<GarminIntensityMinutesData> GetIntensityMinutesData(DateTime date,
        CancellationToken cancellationToken = default)
    {
        var intensityMinutesUrl = $"{IntensityMinutesDailyUrl}{date:yyyy-MM-dd}";

        return _context.GetAndDeserialize<GarminIntensityMinutesData>(intensityMinutesUrl, cancellationToken);
    }

    public Task<GarminAllDayStress> GetAllDayStress(DateTime date, CancellationToken cancellationToken = default)
    {
        var allDayStressUrl = $"{AllDayStressUrl}{date:yyyy-MM-dd}";

        return _context.GetAndDeserialize<GarminAllDayStress>(allDayStressUrl, cancellationToken);
    }

    public Task<GarminAllDayEvent[]> GetAllDayEvents(DateTime date, CancellationToken cancellationToken = default)
    {
        var allDayEventsUrl = $"{AllDayEventsUrl}?calendarDate={date:yyyy-MM-dd}";

        return _context.GetAndDeserialize<GarminAllDayEvent[]>(allDayEventsUrl, cancellationToken);
    }

    public Task<GarminFloorsData> GetFloors(DateTime date, CancellationToken cancellationToken = default)
    {
        return _context.GetAndDeserialize<GarminFloorsData>($"{FloorsChartUrl}{date:yyyy-MM-dd}", cancellationToken);
    }

    public Task<GarminFitnessAge> GetFitnessAge(DateTime date, CancellationToken cancellationToken = default)
    {
        var fitnessAgeUrl = $"{FitnessAgeUrl}{date:yyyy-MM-dd}";

        return _context.GetAndDeserialize<GarminFitnessAge>(fitnessAgeUrl, cancellationToken);
    }

    public Task<GarminHeartRateZone[]> GetHeartRateZones(CancellationToken cancellationToken = default)
    {
        return _context.GetAndDeserialize<GarminHeartRateZone[]>(HeartRateZonesUrl, cancellationToken);
    }

    public Task<GarminPowerZone[]> GetPowerZones(CancellationToken cancellationToken = default)
    {
        var powerZonesUrl = $"{PowerZonesUrl}/sports/all";

        return _context.GetAndDeserialize<GarminPowerZone[]>(powerZonesUrl, cancellationToken);
    }

    public Task<GarminPowerZone> GetPowerZonesForSport(string sport, CancellationToken cancellationToken = default)
    {
        var powerZonesUrl = $"{PowerZonesUrl}/sport/{sport}";

        return _context.GetAndDeserialize<GarminPowerZone>(powerZonesUrl, cancellationToken);
    }

    public Task<GarminBodyBatteryData[]> GetWelnessBodyBatteryData(DateTime startDate, DateTime endDate,
        CancellationToken cancellationToken = default)
    {
        EnsureDateRange(startDate, endDate);

        return GetInChunks(startDate, endDate, BodyBatteryMaxDays, (start, end) =>
            _context.GetAndDeserialize<GarminBodyBatteryData[]>(
                $"{BodyBatteryUrl}?startDate={start:yyyy-MM-dd}&endDate={end:yyyy-MM-dd}", cancellationToken));
    }

    #endregion

    #region BloodPressure

    public Task<GarminBloodPressureDaily> GetBloodPressureDaily(DateTime date,
        CancellationToken cancellationToken = default)
    {
        var bloodPressureUrl = $"{BloodPressureUrl}/dayview/{date:yyyy-MM-dd}";

        return _context.GetAndDeserialize<GarminBloodPressureDaily>(bloodPressureUrl, cancellationToken);
    }

    public Task<GarminBloodPressureMeasurement[]> GetBloodPressureRange(DateTime startDate, DateTime endDate,
        CancellationToken cancellationToken = default)
    {
        EnsureDateRange(startDate, endDate);

        var bloodPressureUrl = $"{BloodPressureUrl}/daily/last/{startDate:yyyy-MM-dd}/{endDate:yyyy-MM-dd}";

        return _context.GetAndDeserialize<GarminBloodPressureMeasurement[]>(bloodPressureUrl, cancellationToken);
    }

    #endregion

    #region Workouts

    public Task<GarminWorkout> GetWorkout(long workoutId, CancellationToken cancellationToken = default)
    {
        var workoutUrl = $"{WorkoutUrl}{workoutId}";

        return _context.GetAndDeserialize<GarminWorkout>(workoutUrl, cancellationToken);
    }

    public Task<GarminWorkoutTypes> GetWorkoutTypes(CancellationToken cancellationToken = default)
    {
        var workoutUrl = $"{WorkoutUrl}types";

        return _context.GetAndDeserialize<GarminWorkoutTypes>(workoutUrl, cancellationToken);
    }

    public Task<GarminWorkout[]> GetWorkouts(WorkoutsParameters parameters,
        CancellationToken cancellationToken = default)
    {
        var workoutsUrl = $"{WorkoutsUrl}?{parameters.ToQueryParams()}";

        return _context.GetAndDeserialize<GarminWorkout[]>(workoutsUrl, cancellationToken);
    }

    #endregion

    #region Reports

    public Task<GarminReportHrvStatus> GetReportHrvStatus(DateTime startDate, DateTime endDate,
        CancellationToken cancellationToken = default)
    {
        EnsureDateRange(startDate, endDate, ReportHrvStatusMaxDays);

        var hrvUrl =
            $"{ReportHrvStatusUrl}{startDate:yyyy-MM-dd}/{endDate:yyyy-MM-dd}";

        return _context.GetAndDeserialize<GarminReportHrvStatus>(hrvUrl, cancellationToken);
    }

    #endregion

    #region Weight

    public Task<GarminWeightRange> GetWeightRange(DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default)
    {
        EnsureDateRange(startDate, endDate);

        var weightUrl = $"{WeightUrl}/range/{startDate:yyyy-MM-dd}/{endDate:yyyy-MM-dd}?includeAll=true";

        return _context.GetAndDeserialize<GarminWeightRange>(weightUrl, cancellationToken);
    }

    public Task<GarminDailyWeighIns> GetDailyWeighIns(DateTime date, CancellationToken cancellationToken = default)
    {
        return _context.GetAndDeserialize<GarminDailyWeighIns>(
            $"{WeightUrl}/dayview/{date:yyyy-MM-dd}?includeAll=true", cancellationToken);
    }

    #endregion

    #region Date ranges

    // Longest range Garmin answers, in days counting both ends, measured against the API in 2026-12.
    // Longer ranges get HTTP 400.
    private const int CaloriesDailyMaxDays = 28;
    private const int BodyBatteryMaxDays = 31;
    private const int WeeklyIntensityMinutesMaxDays = 366;
    private const int ReportHrvStatusMaxDays = 367;
    private const int MaxWeeks = 52;

    private static void EnsureDateRange(DateTime startDate, DateTime endDate, int? maxDays = null)
    {
        if (startDate.Date > endDate.Date)
        {
            throw new ArgumentException($"{nameof(startDate)} must not be after {nameof(endDate)}.", nameof(startDate));
        }

        var days = (endDate.Date - startDate.Date).Days + 1;
        if (days > maxDays)
        {
            throw new ArgumentException(
                $"Garmin accepts at most {maxDays} days here, the range has {days}.", nameof(endDate));
        }
    }

    private static void EnsureWeeks(int weeks)
    {
        if (weeks is < 1 or > MaxWeeks)
        {
            throw new ArgumentOutOfRangeException(nameof(weeks), weeks, $"Garmin accepts 1 to {MaxWeeks} weeks.");
        }
    }

    /// <summary>
    /// Splits a range longer than Garmin accepts into consecutive requests of daily entries,
    /// which never overlap, and joins the results in date order.
    /// </summary>
    private static async Task<T[]> GetInChunks<T>(DateTime startDate, DateTime endDate, int maxDays,
        Func<DateTime, DateTime, Task<T[]>> request)
    {
        var results = new List<T>();
        var last = endDate.Date;

        for (var chunkStart = startDate.Date; chunkStart <= last; chunkStart = chunkStart.AddDays(maxDays))
        {
            var chunkEnd = chunkStart.AddDays(maxDays - 1);
            var chunk = await request(chunkStart, chunkEnd < last ? chunkEnd : last);
            if (chunk is not null)
            {
                results.AddRange(chunk);
            }
        }

        return results.ToArray();
    }

    #endregion
}