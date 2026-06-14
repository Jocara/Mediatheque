using MonCarnetDeVoyage.Models;

namespace MonCarnetDeVoyage.Services;

public interface IEtapeService
{
    Task InitializeAsync();
    Task<List<Etape>> GetEtapesForVoyageAsync(int voyageId);
    Task<Etape?> GetEtapeByIdAsync(int id);
    Task<int> SaveEtapeAsync(Etape etape);
    Task<int> DeleteEtapeAsync(Etape etape);
    Task<VoyageStats> GetVoyageStatsAsync(int voyageId);
}
