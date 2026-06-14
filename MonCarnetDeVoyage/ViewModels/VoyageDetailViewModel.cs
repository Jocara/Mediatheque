using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MonCarnetDeVoyage.Models;
using MonCarnetDeVoyage.Services;

namespace MonCarnetDeVoyage.ViewModels;

[QueryProperty(nameof(VoyageId), "VoyageId")]
public partial class VoyageDetailViewModel : BaseViewModel
{
    private readonly IVoyageService _voyageService;
    private readonly IEtapeService _etapeService;

    [ObservableProperty] private int _voyageId;
    [ObservableProperty] private string _voyageTitle = string.Empty;
    [ObservableProperty] private string _destination = string.Empty;
    [ObservableProperty] private string _country = string.Empty;
    [ObservableProperty] private DateTime _startDate = DateTime.Today;
    [ObservableProperty] private DateTime _endDate = DateTime.Today.AddDays(7);
    [ObservableProperty] private string _description = string.Empty;
    [ObservableProperty] private string _notes = string.Empty;
    [ObservableProperty] private bool _isEditing;
    [ObservableProperty] private string _selectedStatus = "Planifié";
    [ObservableProperty] private int _etapesCount;

    public List<string> StatusOptions { get; } = new() { "Planifié", "En cours", "Terminé" };

    public VoyageDetailViewModel(IVoyageService voyageService, IEtapeService etapeService)
    {
        _voyageService = voyageService;
        _etapeService = etapeService;
    }

    partial void OnVoyageIdChanged(int value)
    {
        if (value > 0)
        {
            LoadVoyageCommand.ExecuteAsync(null);
            _ = LoadEtapesCountAsync();
        }
    }

    private async Task LoadEtapesCountAsync()
    {
        EtapesCount = await _etapeService.GetEtapeCountForVoyageAsync(VoyageId);
    }

    [RelayCommand]
    private async Task LoadVoyageAsync()
    {
        if (VoyageId <= 0) return;
        try
        {
            IsBusy = true;
            IsEditing = true;
            Title = "Modifier Voyage";
            var voyage = await _voyageService.GetVoyageByIdAsync(VoyageId);
            if (voyage is null) return;
            VoyageTitle = voyage.Title;
            Destination = voyage.Destination;
            Country = voyage.Country;
            StartDate = voyage.StartDate;
            EndDate = voyage.EndDate;
            Description = voyage.Description;
            Notes = voyage.Notes;
            SelectedStatus = voyage.Status switch
            {
                VoyageStatus.EnCours => "En cours",
                VoyageStatus.Termine => "Terminé",
                _ => "Planifié"
            };
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Erreur", $"Impossible de charger le voyage: {ex.Message}", "OK");
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        if (string.IsNullOrWhiteSpace(VoyageTitle))
        {
            await Shell.Current.DisplayAlert("Validation", "Le titre est obligatoire.", "OK");
            return;
        }
        if (string.IsNullOrWhiteSpace(Destination))
        {
            await Shell.Current.DisplayAlert("Validation", "La destination est obligatoire.", "OK");
            return;
        }
        if (EndDate < StartDate)
        {
            await Shell.Current.DisplayAlert("Validation", "La date de fin doit être après la date de début.", "OK");
            return;
        }

        try
        {
            IsBusy = true;
            var status = SelectedStatus switch
            {
                "En cours" => VoyageStatus.EnCours,
                "Terminé" => VoyageStatus.Termine,
                _ => VoyageStatus.Planifie
            };

            var voyage = new Voyage
            {
                Id = VoyageId,
                Title = VoyageTitle,
                Destination = Destination,
                Country = Country,
                StartDate = StartDate,
                EndDate = EndDate,
                Description = Description,
                Notes = Notes,
                Status = status
            };

            if (VoyageId == 0)
                voyage.CreatedAt = DateTime.Now;

            await _voyageService.SaveVoyageAsync(voyage);
            await Shell.Current.GoToAsync("..");
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Erreur", $"Impossible de sauvegarder: {ex.Message}", "OK");
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task CancelAsync() => await Shell.Current.GoToAsync("..");

    [RelayCommand]
    private async Task NavigateToEtapesAsync()
    {
        await Shell.Current.GoToAsync(
            $"EtapesPage?voyageId={VoyageId}&voyageTitle={Uri.EscapeDataString(VoyageTitle)}");
    }

    [RelayCommand]
    private async Task NavigateToMapAsync()
    {
        await Shell.Current.GoToAsync(
            $"MapPage?voyageId={VoyageId}&voyageTitle={Uri.EscapeDataString(VoyageTitle)}");
    }

    public async Task RefreshEtapesCountAsync()
    {
        if (VoyageId > 0)
            await LoadEtapesCountAsync();
    }

    public void ResetForNew()
    {
        VoyageId = 0;
        VoyageTitle = string.Empty;
        Destination = string.Empty;
        Country = string.Empty;
        StartDate = DateTime.Today;
        EndDate = DateTime.Today.AddDays(7);
        Description = string.Empty;
        Notes = string.Empty;
        SelectedStatus = "Planifié";
        IsEditing = false;
        EtapesCount = 0;
        Title = "Nouveau Voyage";
    }
}
