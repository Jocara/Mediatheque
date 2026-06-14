using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MonCarnetDeVoyage.Models;
using MonCarnetDeVoyage.Services;
using System.Collections.ObjectModel;

namespace MonCarnetDeVoyage.ViewModels;

[QueryProperty(nameof(VoyageId), "voyageId")]
[QueryProperty(nameof(VoyageTitle), "voyageTitle")]
public partial class EtapesViewModel : BaseViewModel
{
    private readonly IEtapeService _etapeService;

    [ObservableProperty]
    private int voyageId;

    [ObservableProperty]
    private string voyageTitle = string.Empty;

    [ObservableProperty]
    private VoyageStats stats = new();

    public ObservableCollection<Etape> Etapes { get; } = new();

    public EtapesViewModel(IEtapeService etapeService)
    {
        _etapeService = etapeService;
        Title = "Étapes du voyage";
    }

    partial void OnVoyageIdChanged(int value)
    {
        if (value > 0)
            _ = LoadEtapesAsync();
    }

    [RelayCommand]
    private async Task LoadEtapesAsync()
    {
        if (IsBusy) return;
        IsBusy = true;
        try
        {
            Etapes.Clear();
            var etapes = await _etapeService.GetEtapesForVoyageAsync(VoyageId);
            foreach (var etape in etapes)
                Etapes.Add(etape);

            Stats = await _etapeService.GetVoyageStatsAsync(VoyageId);
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task AddEtapeAsync()
    {
        await Shell.Current.GoToAsync($"etapedetail?voyageId={VoyageId}&voyageTitle={Uri.EscapeDataString(VoyageTitle)}");
    }

    [RelayCommand]
    private async Task SelectEtapeAsync(Etape etape)
    {
        if (etape is null) return;
        await Shell.Current.GoToAsync($"etapedetail?voyageId={VoyageId}&voyageTitle={Uri.EscapeDataString(VoyageTitle)}&etapeId={etape.Id}");
    }

    [RelayCommand]
    private async Task OpenMapAsync()
    {
        await Shell.Current.GoToAsync($"map?voyageId={VoyageId}&voyageTitle={Uri.EscapeDataString(VoyageTitle)}");
    }
}
