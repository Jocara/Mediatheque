using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MonCarnetDeVoyage.Models;
using MonCarnetDeVoyage.Services;
using System.Collections.ObjectModel;

namespace MonCarnetDeVoyage.ViewModels;

public partial class VoyagesViewModel : BaseViewModel
{
    private readonly IVoyageService _voyageService;

    [ObservableProperty]
    private ObservableCollection<Voyage> _voyages = new();

    [ObservableProperty]
    private ObservableCollection<Voyage> _filteredVoyages = new();

    [ObservableProperty]
    private string _searchText = string.Empty;

    [ObservableProperty]
    private string _selectedFilter = "Tous";

    public List<string> FilterOptions { get; } = new() { "Tous", "Planifié", "En cours", "Terminé" };

    public VoyagesViewModel(IVoyageService voyageService)
    {
        _voyageService = voyageService;
        Title = "Mon Carnet de Voyage";
    }

    partial void OnSearchTextChanged(string value)
    {
        ApplyFilter();
    }

    partial void OnSelectedFilterChanged(string value)
    {
        ApplyFilter();
    }

    [RelayCommand]
    private async Task LoadVoyagesAsync()
    {
        if (IsBusy) return;

        try
        {
            IsBusy = true;
            var voyages = await _voyageService.GetAllVoyagesAsync();
            Voyages.Clear();
            foreach (var voyage in voyages)
                Voyages.Add(voyage);

            ApplyFilter();
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Erreur", $"Impossible de charger les voyages: {ex.Message}", "OK");
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task DeleteVoyageAsync(Voyage voyage)
    {
        if (voyage is null) return;

        bool confirm = await Shell.Current.DisplayAlert("Supprimer", $"Supprimer le voyage \"{voyage.Title}\" ?", "Supprimer", "Annuler");
        if (!confirm) return;
        try
        {
            await _voyageService.DeleteVoyageAsync(voyage);
            Voyages.Remove(voyage);
            ApplyFilter();
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Erreur", $"Impossible de supprimer: {ex.Message}", "OK");
        }
    }

    [RelayCommand]
    private async Task AddVoyageAsync()
    {
        await Shell.Current.GoToAsync("VoyageDetailPage");
    }

    [RelayCommand]
    private async Task EditVoyageAsync(Voyage voyage)
    {
        if (voyage is null) return;
        await Shell.Current.GoToAsync($"VoyageDetailPage?VoyageId={voyage.Id}");
    }

    public void ApplyFilter()
    {
        IEnumerable<Voyage> filtered = Voyages;

        if (!string.IsNullOrWhiteSpace(SearchText))
        {
            var lower = SearchText.ToLowerInvariant();
            filtered = filtered.Where(v =>
                v.Title.Contains(lower, StringComparison.OrdinalIgnoreCase) ||
                v.Destination.Contains(lower, StringComparison.OrdinalIgnoreCase) ||
                v.Country.Contains(lower, StringComparison.OrdinalIgnoreCase));
        }

        filtered = SelectedFilter switch
        {
            "Planifié" => filtered.Where(v => v.Status == VoyageStatus.Planifie),
            "En cours" => filtered.Where(v => v.Status == VoyageStatus.EnCours),
            "Terminé" => filtered.Where(v => v.Status == VoyageStatus.Termine),
            _ => filtered
        };

        FilteredVoyages.Clear();
        foreach (var voyage in filtered)
            FilteredVoyages.Add(voyage);
    }

    public async Task OnAppearingAsync()
    {
        await LoadVoyagesAsync();
    }
}
