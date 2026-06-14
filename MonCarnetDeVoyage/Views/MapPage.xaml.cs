using MonCarnetDeVoyage.Models;
using MonCarnetDeVoyage.ViewModels;

namespace MonCarnetDeVoyage.Views;

public partial class MapPage : ContentPage
{
    private readonly MapViewModel _viewModel;

    public MapPage(MapViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.OnAppearingAsync();
    }

    private async void OnOpenMapClicked(object sender, EventArgs e)
    {
        if ((sender as Button)?.BindingContext is Etape etape)
            await _viewModel.OpenInMapsCommand.ExecuteAsync(etape);
    }
}
