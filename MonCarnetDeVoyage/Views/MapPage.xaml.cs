using Microsoft.Maui.Controls.Maps;
using Microsoft.Maui.Maps;
using MonCarnetDeVoyage.ViewModels;

namespace MonCarnetDeVoyage.Views;

public partial class MapPage : ContentPage
{
    private readonly MapViewModel _viewModel;

    public MapPage(MapViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.LoadMapDataCommand.ExecuteAsync(null);
        UpdateMapRegion();
        DrawRoute();
    }

    private void UpdateMapRegion()
    {
        if (_viewModel.Pins.Count > 0)
        {
            VoyageMap.MoveToRegion(_viewModel.MapRegion);
        }
    }

    private void DrawRoute()
    {
        // Remove existing polylines
        var toRemove = VoyageMap.MapElements.OfType<Polyline>().ToList();
        foreach (var p in toRemove)
            VoyageMap.MapElements.Remove(p);

        if (_viewModel.RouteLocations.Count < 2) return;

        var polyline = new Polyline
        {
            StrokeColor = Color.FromArgb("#4CAF50"),
            StrokeWidth = 4
        };

        foreach (var loc in _viewModel.RouteLocations)
            polyline.Geopath.Add(loc);

        VoyageMap.MapElements.Add(polyline);
    }
}
