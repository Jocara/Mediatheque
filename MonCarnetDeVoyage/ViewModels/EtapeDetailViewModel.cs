using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MonCarnetDeVoyage.Models;
using MonCarnetDeVoyage.Services;

namespace MonCarnetDeVoyage.ViewModels;

[QueryProperty(nameof(EtapeId), "etapeId")]
[QueryProperty(nameof(VoyageId), "voyageId")]
public partial class EtapeDetailViewModel : BaseViewModel
{
    private readonly IEtapeService _etapeService;

    [ObservableProperty] private int _etapeId;
    [ObservableProperty] private int _voyageId;
    [ObservableProperty] private string _etapeTitle = string.Empty;
    [ObservableProperty] private string _location = string.Empty;
    [ObservableProperty] private DateTime _date = DateTime.Today;
    [ObservableProperty] private string _description = string.Empty;
    [ObservableProperty] private string _weatherNote = string.Empty;
    [ObservableProperty] private string _selectedMood = "Bien 🙂";
    [ObservableProperty] private string _latitudeText = string.Empty;
    [ObservableProperty] private string _longitudeText = string.Empty;
    [ObservableProperty] private bool _isEditing;

    public List<string> MoodOptions { get; } = new()
    {
        "Excellent 😄", "Bien 🙂", "Moyen 😐", "Difficile 😓"
    };

    public EtapeDetailViewModel(IEtapeService etapeService)
    {
        _etapeService = etapeService;
        Title = "Nouvelle étape";
    }

    partial void OnEtapeIdChanged(int value)
    {
        if (value > 0)
        {
            IsEditing = true;
            Title = "Modifier l'étape";
            _ = LoadEtapeAsync(value);
        }
        else
        {
            IsEditing = false;
            Title = "Nouvelle étape";
        }
    }

    private async Task LoadEtapeAsync(int id)
    {
        if (IsBusy) return;
        try
        {
            IsBusy = true;
            var etape = await _etapeService.GetEtapeByIdAsync(id);
            if (etape is null) return;
            EtapeTitle = etape.Title;
            Location = etape.Location;
            Date = etape.Date;
            Description = etape.Description;
            WeatherNote = etape.WeatherNote;
            SelectedMood = MoodToString(etape.Mood);
            LatitudeText = etape.Latitude?.ToString("F6") ?? string.Empty;
            LongitudeText = etape.Longitude?.ToString("F6") ?? string.Empty;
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
    private async Task SaveAsync()
    {
        if (string.IsNullOrWhiteSpace(EtapeTitle))
        {
            await Shell.Current.DisplayAlert("Validation", "Le titre est obligatoire.", "OK");
            return;
        }
        if (IsBusy) return;
        try
        {
            IsBusy = true;
            double? lat = double.TryParse(LatitudeText.Replace(',', '.'),
                System.Globalization.NumberStyles.Float,
                System.Globalization.CultureInfo.InvariantCulture, out var parsedLat)
                ? parsedLat : null;
            double? lon = double.TryParse(LongitudeText.Replace(',', '.'),
                System.Globalization.NumberStyles.Float,
                System.Globalization.CultureInfo.InvariantCulture, out var parsedLon)
                ? parsedLon : null;

            var etape = new Etape
            {
                Id = EtapeId,
                VoyageId = VoyageId,
                Title = EtapeTitle.Trim(),
                Location = Location.Trim(),
                Date = Date,
                Description = Description.Trim(),
                WeatherNote = WeatherNote.Trim(),
                Mood = StringToMood(SelectedMood),
                Latitude = lat,
                Longitude = lon
            };

            await _etapeService.SaveEtapeAsync(etape);
            await Shell.Current.GoToAsync("..");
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
    private async Task CancelAsync() => await Shell.Current.GoToAsync("..");

    private static string MoodToString(EtapeMood mood) => mood switch
    {
        EtapeMood.Excellent => "Excellent 😄",
        EtapeMood.Bien      => "Bien 🙂",
        EtapeMood.Moyen     => "Moyen 😐",
        EtapeMood.Difficile => "Difficile 😓",
        _ => "Bien 🙂"
    };

    private static EtapeMood StringToMood(string mood) => mood switch
    {
        var m when m.StartsWith("Excellent") => EtapeMood.Excellent,
        var m when m.StartsWith("Bien")      => EtapeMood.Bien,
        var m when m.StartsWith("Moyen")     => EtapeMood.Moyen,
        var m when m.StartsWith("Difficile") => EtapeMood.Difficile,
        _ => EtapeMood.Bien
    };
}
