using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MonCarnetDeVoyage.Models;
using MonCarnetDeVoyage.Services;

namespace MonCarnetDeVoyage.ViewModels;

[QueryProperty(nameof(VoyageId), "voyageId")]
public partial class VoyageDetailViewModel : BaseViewModel
{
    private readonly IVoyageService _voyageService;

    [ObservableProperty]
    private int _voyageId;

    [ObservableProperty]
    private string _voyageTitle = string.Empty;

    [ObservableProperty]
    private string _destination = string.Empty;

    [ObservableProperty]
    private string _country = string.Empty;

    [ObservableProperty]
    private DateTime _startDate = DateTime.Today;

    [ObservableProperty]
    private DateTime _endDate = DateTime.Today.AddDays(7);

    [ObservableProperty]
    private string _description = string.Empty;

    [ObservableProperty]
    private string _notes = string.Empty;

    [ObservableProperty]
    private VoyageStatus _status = VoyageStatus.Planifie;

    [ObservableProperty]
    private bool _isEditing;

    [ObservableProperty]
    private string _selectedStatus = "Planifié";

    public List<string> StatusOptions { get; } = new() { "Planifié", "En cours", "Terminé" };

    public VoyageDetailViewModel(IVoyageService voyageService)
    {
        _voyageService = voyageService;
    }

    partial void OnVoyageIdChanged(int value)
    {
        if (value > 0)
        {
            IsEditing = true;
            Title = "Modifier Voyage";
            _ = LoadVoyageAsync(value);
        }
        else
        {
            IsEditing = false;
            Title = "Nouveau Voyage";
        }
    }

    public async Task LoadVoyageAsync(int id)
    {
        if (IsBusy) return;

        try
        {
            IsBusy = true;
            var voyage = await _voyageService.GetVoyageByIdAsync(id);
            if (voyage is not null)
            {
                VoyageTitle = voyage.Title;
                Destination = voyage.Destination;
                Country = voyage.Country;
                StartDate = voyage.StartDate;
                EndDate = voyage.EndDate;
                Description = voyage.Description;
                Notes = voyage.Notes;
                Status = voyage.Status;
                SelectedStatus = StatusToString(voyage.Status);
            }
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

        if (IsBusy) return;

        try
        {
            IsBusy = true;

            var voyage = new Voyage
            {
                Id = VoyageId,
                Title = VoyageTitle.Trim(),
                Destination = Destination.Trim(),
                Country = Country.Trim(),
                StartDate = StartDate,
                EndDate = EndDate,
                Description = Description.Trim(),
                Notes = Notes.Trim(),
                Status = StringToStatus(SelectedStatus)
            };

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
    private async Task CancelAsync()
    {
        await Shell.Current.GoToAsync("..");
    }

    [RelayCommand]
    private async Task ViewEtapesAsync()
    {
        await Shell.Current.GoToAsync($"etapes?voyageId={VoyageId}&voyageTitle={Uri.EscapeDataString(VoyageTitle ?? string.Empty)}");
    }

    [RelayCommand]
    private async Task ViewMapAsync()
    {
        await Shell.Current.GoToAsync($"map?voyageId={VoyageId}&voyageTitle={Uri.EscapeDataString(VoyageTitle ?? string.Empty)}");
    }

    private static string StatusToString(VoyageStatus status) => status switch
    {
        VoyageStatus.Planifie => "Planifié",
        VoyageStatus.EnCours => "En cours",
        VoyageStatus.Termine => "Terminé",
        _ => "Planifié"
    };

    private static VoyageStatus StringToStatus(string status) => status switch
    {
        "Planifié" => VoyageStatus.Planifie,
        "En cours" => VoyageStatus.EnCours,
        "Terminé" => VoyageStatus.Termine,
        _ => VoyageStatus.Planifie
    };
}
