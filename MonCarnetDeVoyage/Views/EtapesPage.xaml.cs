using MonCarnetDeVoyage.Models;
using MonCarnetDeVoyage.ViewModels;

namespace MonCarnetDeVoyage.Views;

public partial class EtapesPage : ContentPage
{
    private readonly EtapesViewModel _viewModel;

    public EtapesPage(EtapesViewModel viewModel)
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

    private async void OnEtapeTapped(object sender, TappedEventArgs e)
    {
        if ((sender as BindableObject)?.BindingContext is Etape etape)
            await _viewModel.EditEtapeCommand.ExecuteAsync(etape);
    }

    private async void OnEditEtapeInvoked(object sender, EventArgs e)
    {
        if ((sender as SwipeItem)?.BindingContext is Etape etape)
            await _viewModel.EditEtapeCommand.ExecuteAsync(etape);
    }

    private async void OnDeleteEtapeInvoked(object sender, EventArgs e)
    {
        if ((sender as SwipeItem)?.BindingContext is Etape etape)
            await _viewModel.DeleteEtapeCommand.ExecuteAsync(etape);
    }
}
