using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Garmin.Connect.Models;

namespace Garmin.Connect;

public partial class GarminConnectClient
{
    private const string MetricsUrl = "/metrics-service/metrics";
    private const string BiometricUrl = "/biometric-service/biometric";

    private static readonly string[] RacePredictionAggregations = ["daily", "monthly"];

    public Task<GarminTrainingReadiness[]> GetTrainingReadiness(DateTime date, CancellationToken cancellationToken = default) =>
        _context.GetAndDeserialize<GarminTrainingReadiness[]>(
            $"{MetricsUrl}/trainingreadiness/{date:yyyy-MM-dd}", cancellationToken);

    public Task<GarminTrainingStatus> GetTrainingStatus(DateTime date, CancellationToken cancellationToken = default) =>
        _context.GetAndDeserialize<GarminTrainingStatus>(
            $"{MetricsUrl}/trainingstatus/aggregated/{date:yyyy-MM-dd}", cancellationToken);

    public Task<GarminMaxMetrics[]> GetMaxMetrics(DateTime startDate, DateTime endDate,
        CancellationToken cancellationToken = default)
    {
        EnsureDateRange(startDate, endDate);

        return _context.GetAndDeserialize<GarminMaxMetrics[]>(
            $"{MetricsUrl}/maxmet/daily/{startDate:yyyy-MM-dd}/{endDate:yyyy-MM-dd}", cancellationToken);
    }

    public async Task<GarminRacePrediction> GetLatestRacePredictions(CancellationToken cancellationToken = default)
    {
        var displayName = await GetDisplayName(cancellationToken);

        return await _context.GetAndDeserialize<GarminRacePrediction>(
            $"{MetricsUrl}/racepredictions/latest/{displayName}", cancellationToken);
    }

    /// <param name="aggregation"><c>daily</c> or <c>monthly</c>.</param>
    public async Task<GarminRacePrediction[]> GetRacePredictions(DateTime startDate, DateTime endDate,
        string aggregation = "daily", CancellationToken cancellationToken = default)
    {
        EnsureDateRange(startDate, endDate);
        if (!RacePredictionAggregations.Contains(aggregation))
        {
            throw new ArgumentException(
                $"{nameof(aggregation)} must be one of {string.Join(", ", RacePredictionAggregations)}.", nameof(aggregation));
        }

        var displayName = await GetDisplayName(cancellationToken);

        return await _context.GetAndDeserialize<GarminRacePrediction[]>(
            $"{MetricsUrl}/racepredictions/{aggregation}/{displayName}" +
            $"?fromCalendarDate={startDate:yyyy-MM-dd}&toCalendarDate={endDate:yyyy-MM-dd}", cancellationToken);
    }

    public Task<GarminLactateThreshold[]> GetLactateThreshold(CancellationToken cancellationToken = default) =>
        _context.GetAndDeserialize<GarminLactateThreshold[]>($"{BiometricUrl}/latestLactateThreshold", cancellationToken);

    public Task<GarminFunctionalThresholdPower> GetCyclingFtp(CancellationToken cancellationToken = default) =>
        _context.GetAndDeserialize<GarminFunctionalThresholdPower>(
            $"{BiometricUrl}/latestFunctionalThresholdPower/CYCLING", cancellationToken);
}