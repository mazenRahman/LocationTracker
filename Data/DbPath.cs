namespace MauiHeatMap.Data;

public static class DbPath
{
    public static string Get() =>
        Path.Combine(FileSystem.AppDataDirectory, "locations.db3");
}
