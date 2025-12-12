using Microsoft.Maui.Controls.Maps;
using Microsoft.Maui.Maps;
using MauiHeatMap.Models;

namespace MauiHeatMap.Services;

public sealed class HeatmapRenderer
{
    private const double CellSizeDegrees = 0.0015;

    public void Render(Map map, IReadOnlyList<LocationPoint> points)
    {
        map.MapElements.Clear();
        if (points.Count == 0) return;

        var bins = points
            .GroupBy(p => (
                Lat: Math.Round(p.Latitude / CellSizeDegrees) * CellSizeDegrees,
                Lon: Math.Round(p.Longitude / CellSizeDegrees) * CellSizeDegrees
            ))
            .Select(g => new
            {
                Center = new Location(g.Key.Lat, g.Key.Lon),
                Count = g.Count()
            })
            .ToList();

        var max = bins.Max(b => b.Count);

        foreach (var b in bins)
        {
            var intensity = (double)b.Count / max;
            var radiusMeters = 20 + (intensity * 90);
            var alpha = 0.12 + (intensity * 0.55);

            map.MapElements.Add(new Circle
            {
                Center = b.Center,
                Radius = new Distance(radiusMeters),
                StrokeWidth = 0,
                FillColor = Color.FromRgba(255, 0, 0, alpha)
            });
        }
    }
}
