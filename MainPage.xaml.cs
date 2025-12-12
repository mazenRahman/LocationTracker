using Microsoft.Maui.Maps;
using MauiHeatMap.Data;
using MauiHeatMap.Services;

namespace MauiHeatMap;

public partial class MainPage : ContentPage
{
    private readonly SQLiteLocationStore _store;
    private readonly LocationTracker _tracker;
    private readonly HeatmapRenderer _renderer;

    public MainPage(SQLiteLocationStore store, LocationTracker tracker, HeatmapRenderer renderer)
    {
        InitializeComponent();
        _store = store;
        _tracker = tracker;
        _renderer = renderer;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await _store.InitAsync();
        await EnsureLocationPermissionAsync();
        await CenterMapAsync();
        await RefreshHeatmapAsync();
    }

    private async Task EnsureLocationPermissionAsync()
    {
        var status = await Permissions.CheckStatusAsync<Permissions.LocationWhenInUse>();
        if (status != PermissionStatus.Granted)
            status = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();

        if (status != PermissionStatus.Granted)
            await DisplayAlert("Permission required", "Location permission is required to track and display heatmap.", "OK");
    }

    private async Task CenterMapAsync()
    {
        var loc = await Geolocation.GetLastKnownLocationAsync();
        if (loc == null)
        {
            try
            {
                loc = await Geolocation.GetLocationAsync(new GeolocationRequest(GeolocationAccuracy.Medium, TimeSpan.FromSeconds(10)));
            }
            catch
            {
                return;
            }
        }

        if (loc != null)
        {
            MapView.MoveToRegion(MapSpan.FromCenterAndRadius(
                new Location(loc.Latitude, loc.Longitude),
                Distance.FromKilometers(2)));
        }
    }

    private void OnStartClicked(object sender, EventArgs e)
    {
        _tracker.Start(TimeSpan.FromSeconds(5));
    }

    private void OnStopClicked(object sender, EventArgs e)
    {
        _tracker.Stop();
    }

    private async void OnRefreshClicked(object sender, EventArgs e)
    {
        await RefreshHeatmapAsync();
    }

    private async void OnClearClicked(object sender, EventArgs e)
    {
        await _store.ClearAsync();
        MapView.MapElements.Clear();
    }

    private async Task RefreshHeatmapAsync()
    {
        var points = await _store.GetAllAsync();
        _renderer.Render(MapView, points);

        var last = points.Count > 0 ? points[^1] : null;
        if (last != null)
        {
            MapView.MoveToRegion(MapSpan.FromCenterAndRadius(
                new Location(last.Latitude, last.Longitude),
                Distance.FromKilometers(2)));
        }
    }
}
