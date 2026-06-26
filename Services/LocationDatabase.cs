using SQLite;
using LocationHeatMapApp.Models;

namespace LocationHeatMapApp.Services;

public class LocationDatabase
{
    private SQLiteAsyncConnection? _database;

    private async Task InitializeAsync()
    {
        if (_database != null)
            return;

        string databasePath = Path.Combine(
            FileSystem.AppDataDirectory,
            "locations.db3"
        );

        _database = new SQLiteAsyncConnection(databasePath);

        await _database.CreateTableAsync<LocationRecord>();
    }

    public async Task<List<LocationRecord>> GetLocationsAsync()
    {
        await InitializeAsync();

        return await _database!
            .Table<LocationRecord>()
            .OrderByDescending(location => location.CreatedAt)
            .ToListAsync();
    }

    public async Task SaveLocationAsync(LocationRecord location)
    {
        await InitializeAsync();

        await _database!.InsertAsync(location);
    }

    public async Task ClearLocationsAsync()
    {
        await InitializeAsync();

        await _database!.DeleteAllAsync<LocationRecord>();
    }
}