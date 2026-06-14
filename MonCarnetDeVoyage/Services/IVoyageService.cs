using MonCarnetDeVoyage.Models;

namespace MonCarnetDeVoyage.Services;

public interface IVoyageService
{
    Task<List<Voyage>> GetAllVoyagesAsync();
    Task<Voyage?> GetVoyageByIdAsync(int id);
    Task<List<Voyage>> GetVoyagesByStatusAsync(VoyageStatus status);
    Task<int> SaveVoyageAsync(Voyage voyage);
    Task<int> DeleteVoyageAsync(Voyage voyage);
    Task<List<Voyage>> SearchVoyagesAsync(string query);
}
