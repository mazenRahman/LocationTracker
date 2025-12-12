using MauiHeatMap.Data;
using MauiHeatMap.Models;

namespace MauiHeatMap.Services;

public sealed class LocationTracker
{
    private readonly SQLiteLocationStore _store;
    private CancellationTokenSource? _cts;

    public bool IsRunning => _cts != null;

    public LocationTracker(SQLiteLocationStore store)
    {
        _store = store;
    }

    public void Start(TimeSpan interval)
    {
        if (_cts != null) return;
        _cts = new CancellationTokenSource();
        _ = LoopAsync(interval, _cts.Token);
    }

    public void Stop()
    {
        _cts?.Cancel();
        _cts = null;
    }

    private async Task LoopAsync(TimeSpan interval, CancellationToken ct)
    {
        while (!ct.IsCancellationRequested)
        {
            try
            {
                var request = new GeolocationRequest(GeolocationAccuracy.Best, TimeSpan.FromSeconds(10));
                var loc = await Geolocation.GetLocationAsync(request, ct);

                if (loc != null)
                {
                    await _store.InsertAsync(new LocationPoint
                    {
                        Latitude = loc.Latitude,
                        Longitude = loc.Longitude,
                        AccuracyMeters = loc.Accuracy,
                        TimestampUtc = DateTime.UtcNow
                    });
                }
            }
            catch
            {
            }

            try { await Task.Delay(interval, ct); } catch { }
        }
    }
}
