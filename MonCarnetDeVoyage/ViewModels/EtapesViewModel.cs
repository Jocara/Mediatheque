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
    private int _voyageId;

    [ObservableProperty]
    private string _voyageTitle = string.Empty;

    [ObservableProperty]
    private ObservableCollection<Etape> _etapes = new();

    [ObservableProperty]
    private int _totalJours;

    [ObservableProperty]
    private int _lieuxUniques;

    public EtapesViewModel(IEtapeService etapeService)
    {
        _etapeService = etapeService;
        Title = "Étapes";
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
            foreach (var etape in etapes)
                Etapes.Add(etape);
            ComputeStats(etapes);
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

    private void ComputeStats(List<Etape> etapes)
    {
        LieuxUniques = etapes
            .Select(e => e.Location)
            .Where(l => !string.IsNullOrEmpty(l))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Count();

        if (etapes.Count >= 2)
        {
            var min = etapes.Min(e => e.Date);
            var max = etapes.Max(e => e.Date);
            TotalJours = (int)(max - min).TotalDays + 1;
        }
        else
        {
            TotalJours = etapes.Count;
        }
    }

    [RelayCommand]
    private async Task AddEtapeAsync()
    {
        await Shell.Current.GoToAsync($"EtapeDetailPage?voyageId={VoyageId}");
    }

    [RelayCommand]
    private async Task EditEtapeAsync(Etape etape)
    {
        if (etape is null) return;
        await Shell.Current.GoToAsync($"EtapeDetailPage?etapeId={etape.Id}&voyageId={VoyageId}");
    }

    [RelayCommand]
    private async Task DeleteEtapeAsync(Etape etape)
    {
        if (etape is null) return;
        bool confirm = await Shell.Current.DisplayAlert(
            "Supprimer", $"Supprimer l'étape \"{etape.Title}\" ?", "Oui", "Non");
        if (!confirm) return;

        try
        {
            await _etapeService.DeleteEtapeAsync(etape);
            Etapes.Remove(etape);
            ComputeStats(Etapes.ToList());
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Erreur", ex.Message, "OK");
        }
    }

    [RelayCommand]
    private async Task NavigateToMapAsync()
    {
        await Shell.Current.GoToAsync(
            $"MapPage?voyageId={VoyageId}&voyageTitle={Uri.EscapeDataString(VoyageTitle)}");
    }

    public async Task OnAppearingAsync() => await LoadEtapesAsync();
}
