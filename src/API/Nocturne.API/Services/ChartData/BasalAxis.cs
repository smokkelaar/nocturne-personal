using Nocturne.Core.Models;

namespace Nocturne.API.Services.ChartData;

/// <summary>
/// The upper limit of a basal axis: the highest of the delivered rates and the scheduled rates
/// drawn with them, and 0 for an empty series. A non-empty zero-rate series
/// needs a positive scale so the chart can draw suspension intervals.
/// </summary>
internal static class BasalAxis
{
    private const double ZeroRateAxisMax = 0.1;

    public static double MaxRate(IReadOnlyCollection<BasalPoint> series) =>
        series.Count > 0 ? Math.Max(ZeroRateAxisMax, series.Max(b => Math.Max(b.Rate, b.ScheduledRate ?? 0))) : 0;
}
