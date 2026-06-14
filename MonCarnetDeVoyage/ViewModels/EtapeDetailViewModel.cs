using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MonCarnetDeVoyage.Models;
using MonCarnetDeVoyage.Services;

namespace MonCarnetDeVoyage.ViewModels;

[QueryProperty(nameof(VoyageId), "voyageId")]
[QueryProperty(nameof(VoyageTitle), "voyageTitle")]
[QueryProperty(nameof(EtapeId), "etapeId")]
public partial class EtapeDetailViewModel : BaseViewModel
{
    private readonly IEtapeService _etapeService;

    [ObservableProperty]
    private int voyageId;

    [ObservableProperty]
    private string voyageTitle = string.Empty;

    [ObservableProperty]
    private int etapeId;

    [ObservableProperty]
    private string location = string.Empty;

    [ObservableProperty]
    private DateTime date = DateTime.Today;

    [ObservableProperty]
    private string description = string.Empty;

    [ObservableProperty]
    private string weatherNote = string.Empty;

    [ObservableProperty]
    private string photoPath = string.Empty;

    [ObservableProperty]
    private double latitude;

    [ObservableProperty]
    private double longitude;

    [ObservableProperty]
    private Mood selectedMood = Mood.Bien;

    [ObservableProperty]
    private bool isEditMode;

    public List<Mood> AvailableMoods { get; } = Enum.GetValues<Mood>().ToList();

    public string MoodEmoji(Mood mood) => mood switch
    {
        Mood.Excellent => "😄",
        Mood.Bien => "🙂",
        Mood.Moyen => "😐",
        Mood.Difficile => "😓",
        _ => "🙂"
    };

    public EtapeDetailViewModel(IEtapeService etapeService)
    {
        _etapeService = etapeService;
        Title = "Nouvelle étape";
    }

    partial void OnEtapeIdChanged(int value)
    {
        if (value > 0)
            _ = LoadEtapeAsync(value);
    }

    private async Task LoadEtapeAsync(int id)
    {
        var etape = await _etapeService.GetEtapeByIdAsync(id);
        if (etape is null) return;

        IsEditMode = true;
        Title = "Modifier l'étape";
        Location = etape.Location;
        Date = etape.Date;
        Description = etape.Description;
        WeatherNote = etape.WeatherNote;
        PhotoPath = etape.PhotoPath;
        Latitude = etape.Latitude;
        Longitude = etape.Longitude;
        SelectedMood = etape.Mood;
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        if (string.IsNullOrWhiteSpace(Location))
        {
            await Shell.Current.DisplayAlert("Erreur", "Le lieu est obligatoire.", "OK");
            return;
        }

        var etape = new Etape
        {
            Id = EtapeId,
            VoyageId = VoyageId,
            Title = Location,
            Location = Location,
            Date = Date,
            Description = Description,
            WeatherNote = WeatherNote,
            PhotoPath = PhotoPath,
            Latitude = Latitude,
            Longitude = Longitude,
            Mood = SelectedMood
        };

        await _etapeService.SaveEtapeAsync(etape);
        await Shell.Current.GoToAsync("..");
    }

    [RelayCommand]
    private async Task DeleteAsync()
    {
        if (EtapeId == 0) return;

        bool confirm = await Shell.Current.DisplayAlert("Supprimer", "Supprimer cette étape ?", "Oui", "Non");
        if (!confirm) return;

        var etape = await _etapeService.GetEtapeByIdAsync(EtapeId);
        if (etape is not null)
            await _etapeService.DeleteEtapeAsync(etape);

        await Shell.Current.GoToAsync("..");
    }

    [RelayCommand]
    private async Task PickPhotoAsync()
    {
        try
        {
            var result = await MediaPicker.Default.PickPhotoAsync(new MediaPickerOptions
            {
                Title = "Choisir une photo"
            });

            if (result is not null)
                PhotoPath = result.FullPath;
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Erreur", $"Impossible de charger la photo: {ex.Message}", "OK");
        }
    }

    [RelayCommand]
    private async Task CancelAsync()
    {
        await Shell.Current.GoToAsync("..");
    }
}
