using MonCarnetDeVoyage.Models;
using SQLite;

namespace MonCarnetDeVoyage.Services;

public class EtapeService : IEtapeService
{
    private SQLiteAsyncConnection? _database;
    private readonly string _dbPath;

    public EtapeService()
    {
        _dbPath = Path.Combine(FileSystem.AppDataDirectory, "moncarnet.db");
    }

    public async Task InitializeAsync()
    {
        if (_database is not null)
            return;

        _database = new SQLiteAsyncConnection(_dbPath, SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.Create | SQLiteOpenFlags.SharedCache);
        await _database.CreateTableAsync<Etape>();
    }

    private async Task<SQLiteAsyncConnection> GetDatabaseAsync()
    {
        await InitializeAsync();
        return _database!;
    }

    public async Task<List<Etape>> GetEtapesForVoyageAsync(int voyageId)
    {
        var db = await GetDatabaseAsync();
        return await db.Table<Etape>()
            .Where(e => e.VoyageId == voyageId)
            .OrderBy(e => e.Date)
            .ToListAsync();
    }

    public async Task<Etape?> GetEtapeByIdAsync(int id)
    {
        var db = await GetDatabaseAsync();
        return await db.Table<Etape>().Where(e => e.Id == id).FirstOrDefaultAsync();
    }

    public async Task<int> SaveEtapeAsync(Etape etape)
    {
        var db = await GetDatabaseAsync();
        if (etape.Id == 0)
            return await db.InsertAsync(etape);
        else
            return await db.UpdateAsync(etape);
    }

    public async Task<int> DeleteEtapeAsync(Etape etape)
    {
        var db = await GetDatabaseAsync();
        return await db.DeleteAsync(etape);
    }

    public async Task<VoyageStats> GetVoyageStatsAsync(int voyageId)
    {
        var etapes = await GetEtapesForVoyageAsync(voyageId);

        int totalDays = 0;
        if (etapes.Count > 1)
        {
            var minDate = etapes.Min(e => e.Date);
            var maxDate = etapes.Max(e => e.Date);
            totalDays = (int)(maxDate - minDate).TotalDays + 1;
        }
        else if (etapes.Count == 1)
        {
            totalDays = 1;
        }

        // Count distinct "countries" by extracting last part of location (heuristic)
        var locations = etapes
            .Where(e => !string.IsNullOrWhiteSpace(e.Location))
            .Select(e => e.Location.Split(',').LastOrDefault()?.Trim() ?? e.Location)
            .Distinct()
            .Count();

        // Estimate km using Haversine between consecutive etapes
        double totalKm = 0;
        for (int i = 1; i < etapes.Count; i++)
        {
            totalKm += Haversine(etapes[i - 1].Latitude, etapes[i - 1].Longitude,
                                  etapes[i].Latitude, etapes[i].Longitude);
        }

        return new VoyageStats
        {
            TotalDays = totalDays,
            TotalEtapes = etapes.Count,
            Countries = locations,
            EstimatedKm = totalKm
        };
    }

    private static double Haversine(double lat1, double lon1, double lat2, double lon2)
    {
        const double R = 6371.0;
        var dLat = ToRad(lat2 - lat1);
        var dLon = ToRad(lon2 - lon1);
        var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                Math.Cos(ToRad(lat1)) * Math.Cos(ToRad(lat2)) *
                Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
        var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
        return R * c;
    }

    private static double ToRad(double deg) => deg * (Math.PI / 180);
}
