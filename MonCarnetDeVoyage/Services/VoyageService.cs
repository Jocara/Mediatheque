using MonCarnetDeVoyage.Models;
using SQLite;

namespace MonCarnetDeVoyage.Services;

public class VoyageService : IVoyageService
{
    private SQLiteAsyncConnection? _database;
    private readonly string _dbPath;

    public VoyageService()
    {
        _dbPath = Path.Combine(FileSystem.AppDataDirectory, "voyages.db3");
    }

    private async Task InitializeAsync()
    {
        if (_database is not null)
            return;

        _database = new SQLiteAsyncConnection(_dbPath, SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.Create | SQLiteOpenFlags.SharedCache);
        await _database.CreateTableAsync<Voyage>();
    }

    public async Task<List<Voyage>> GetAllVoyagesAsync()
    {
        await InitializeAsync();
        return await _database!.Table<Voyage>().OrderByDescending(v => v.CreatedAt).ToListAsync();
    }

    public async Task<Voyage?> GetVoyageByIdAsync(int id)
    {
        await InitializeAsync();
        return await _database!.Table<Voyage>().Where(v => v.Id == id).FirstOrDefaultAsync();
    }

    public async Task<List<Voyage>> GetVoyagesByStatusAsync(VoyageStatus status)
    {
        await InitializeAsync();
        return await _database!.Table<Voyage>().Where(v => v.Status == status).OrderByDescending(v => v.CreatedAt).ToListAsync();
    }

    public async Task<int> SaveVoyageAsync(Voyage voyage)
    {
        await InitializeAsync();
        if (voyage.Id != 0)
            return await _database!.UpdateAsync(voyage);
        return await _database!.InsertAsync(voyage);
    }

    public async Task<int> DeleteVoyageAsync(Voyage voyage)
    {
        await InitializeAsync();
        return await _database!.DeleteAsync(voyage);
    }

    public async Task<List<Voyage>> SearchVoyagesAsync(string query)
    {
        await InitializeAsync();
        var lowerQuery = query.ToLowerInvariant();
        var all = await _database!.Table<Voyage>().ToListAsync();
        return all.Where(v =>
            v.Title.Contains(query, StringComparison.OrdinalIgnoreCase) ||
            v.Destination.Contains(query, StringComparison.OrdinalIgnoreCase) ||
            v.Country.Contains(query, StringComparison.OrdinalIgnoreCase) ||
            v.Description.Contains(query, StringComparison.OrdinalIgnoreCase)
        ).OrderByDescending(v => v.CreatedAt).ToList();
    }
}
