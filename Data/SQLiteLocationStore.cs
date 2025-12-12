using SQLite;
using MauiHeatMap.Models;

namespace MauiHeatMap.Data;

public sealed class SQLiteLocationStore
{
    private readonly SQLiteAsyncConnection _db;

    public SQLiteLocationStore(string dbPath)
    {
        _db = new SQLiteAsyncConnection(dbPath);
    }

    public Task InitAsync() => _db.CreateTableAsync<LocationPoint>();

    public Task<int> InsertAsync(LocationPoint p) => _db.InsertAsync(p);

    public Task<List<LocationPoint>> GetAllAsync() =>
        _db.Table<LocationPoint>()
           .OrderBy(x => x.TimestampUtc)
           .ToListAsync();

    public Task<int> ClearAsync() => _db.DeleteAllAsync<LocationPoint>();
}
