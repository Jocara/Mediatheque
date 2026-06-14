using MonCarnetDeVoyage.Models;
using SQLite;

namespace MonCarnetDeVoyage.Services;

public class EtapeService : IEtapeService
{
    private SQLiteAsyncConnection? _database;
    private readonly string _dbPath;

    public EtapeService()
    {
        _dbPath = Path.Combine(FileSystem.AppDataDirectory, "voyages.db3");
    }

    private async Task InitAsync()
    {
        if (_database is not null) return;
        _database = new SQLiteAsyncConnection(_dbPath,
            SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.Create | SQLiteOpenFlags.SharedCache);
        await _database.CreateTableAsync<Etape>();
    }

    public async Task<List<Etape>> GetEtapesForVoyageAsync(int voyageId)
    {
        await InitAsync();
        return await _database!.Table<Etape>()
            .Where(e => e.VoyageId == voyageId)
            .OrderBy(e => e.Date)
            .ToListAsync();
    }

    public async Task<Etape?> GetEtapeByIdAsync(int id)
    {
        await InitAsync();
        return await _database!.Table<Etape>().Where(e => e.Id == id).FirstOrDefaultAsync();
    }

    public async Task<int> SaveEtapeAsync(Etape etape)
    {
        await InitAsync();
        if (etape.Id != 0)
            return await _database!.UpdateAsync(etape);
        etape.CreatedAt = DateTime.Now;
        return await _database!.InsertAsync(etape);
    }

    public async Task<int> DeleteEtapeAsync(Etape etape)
    {
        await InitAsync();
        return await _database!.DeleteAsync(etape);
    }

    public async Task<int> GetEtapeCountForVoyageAsync(int voyageId)
    {
        await InitAsync();
        return await _database!.Table<Etape>().Where(e => e.VoyageId == voyageId).CountAsync();
    }
}
