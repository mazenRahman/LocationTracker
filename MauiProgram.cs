using Microsoft.Maui.Controls.Maps;
using MauiHeatMap.Data;
using MauiHeatMap.Services;

namespace MauiHeatMap;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();

        builder
            .UseMauiApp<App>()
            .UseMauiMaps();

        builder.Services.AddSingleton<SQLiteLocationStore>(_ =>
            new SQLiteLocationStore(DbPath.Get()));

        builder.Services.AddSingleton<LocationTracker>();
        builder.Services.AddSingleton<HeatmapRenderer>();
        builder.Services.AddSingleton<MainPage>();

        return builder.Build();
    }
}
