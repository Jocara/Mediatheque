using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MonCarnetDeVoyage.Models;
using MonCarnetDeVoyage.Services;
using System.Collections.ObjectModel;

namespace MonCarnetDeVoyage.ViewModels;

[QueryProperty(nameof(VoyageId), "voyageId")]
[QueryProperty(nameof(VoyageTitle), "voyageTitle")]
public partial class MapViewModel : BaseViewModel
{
    private readonly IEtapeService _etapeService;

    [ObservableProperty] private int _voyageId;
    [ObservableProperty] private string _voyageTitle = string.Empty;
    [ObservableProperty] private ObservableCollection<Etape> _etapes = new();
    [ObservableProperty] private int _lieuxAvecCoords;

    public MapViewModel(IEtapeService etapeService)
    {
        _etapeService = etapeService;
        Title = "Carte du voyage";
    }

    partial void OnVoyageIdChanged(int value)
    {
        if (value > 0)
            _ = LoadEtapesAsync();
    }

    [RelayCommand]
    private async Task LoadEtapesAsync()
    {
        if (IsBusy || VoyageId <= 0) return;
        try
        {
            IsBusy = true;
            var etapes = await _etapeService.GetEtapesForVoyageAsync(VoyageId);
            Etapes.Clear();
            foreach (var e in etapes)
                Etapes.Add(e);
            LieuxAvecCoords = etapes.Count(e => e.Latitude.HasValue && e.Longitude.HasValue);
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Erreur", ex.Message, "OK");
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task OpenInMapsAsync(Etape etape)
    {
        if (etape is null) return;
        if (!etape.Latitude.HasValue || !etape.Longitude.HasValue)
        {
            await Shell.Current.DisplayAlert(
                "Pas de GPS",
                "Cette étape n'a pas de coordonnées GPS. Ajoutez-en lors de la modification.",
                "OK");
            return;
        }

        var location = new Location(etape.Latitude.Value, etape.Longitude.Value);
        var options = new MapLaunchOptions { Name = etape.Location };
        try
        {
            await Map.Default.OpenAsync(location, options);
        }
        catch
        {
            await Shell.Current.DisplayAlert("Erreur", "Impossible d'ouvrir la carte.", "OK");
        }
    }

    public async Task OnAppearingAsync() => await LoadEtapesAsync();
}
