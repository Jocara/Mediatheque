using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Maui.Controls.Maps;
using Microsoft.Maui.Maps;
using MonCarnetDeVoyage.Models;
using MonCarnetDeVoyage.Services;
using System.Collections.ObjectModel;

namespace MonCarnetDeVoyage.ViewModels;

[QueryProperty(nameof(VoyageId), "voyageId")]
[QueryProperty(nameof(VoyageTitle), "voyageTitle")]
public partial class MapViewModel : BaseViewModel
{
    private readonly IEtapeService _etapeService;

    [ObservableProperty]
    private int voyageId;

    [ObservableProperty]
    private string voyageTitle = string.Empty;

    [ObservableProperty]
    private MapSpan mapRegion = MapSpan.FromCenterAndRadius(
        new Location(46.603354, 1.888334), Distance.FromKilometers(500));

    public ObservableCollection<Pin> Pins { get; } = new();
    public ObservableCollection<Location> RouteLocations { get; } = new();

    public MapViewModel(IEtapeService etapeService)
    {
        _etapeService = etapeService;
        Title = "Carte du voyage";
    }

    partial void OnVoyageIdChanged(int value)
    {
        if (value > 0)
            _ = LoadMapDataAsync();
    }

    [RelayCommand]
    private async Task LoadMapDataAsync()
    {
        if (IsBusy) return;
        IsBusy = true;
        try
        {
            Pins.Clear();
            RouteLocations.Clear();

            var etapes = await _etapeService.GetEtapesForVoyageAsync(VoyageId);
            var validEtapes = etapes.Where(e => e.Latitude != 0 || e.Longitude != 0).ToList();

            foreach (var etape in validEtapes)
            {
                var pin = new Pin
                {
                    Label = etape.Location,
                    Address = $"{etape.FormattedDate} · {etape.MoodEmoji} {etape.MoodLabel}",
                    Location = new Location(etape.Latitude, etape.Longitude),
                    Type = PinType.Place
                };
                Pins.Add(pin);
                RouteLocations.Add(new Location(etape.Latitude, etape.Longitude));
            }

            if (validEtapes.Count > 0)
            {
                var centerLat = validEtapes.Average(e => e.Latitude);
                var centerLon = validEtapes.Average(e => e.Longitude);
                var maxDist = validEtapes.Max(e =>
                    Math.Sqrt(Math.Pow(e.Latitude - centerLat, 2) + Math.Pow(e.Longitude - centerLon, 2)));
                var radius = Math.Max(50, maxDist * 120);
                MapRegion = MapSpan.FromCenterAndRadius(
                    new Location(centerLat, centerLon),
                    Distance.FromKilometers(radius));
            }
        }
        finally
        {
            IsBusy = false;
        }
    }
}
