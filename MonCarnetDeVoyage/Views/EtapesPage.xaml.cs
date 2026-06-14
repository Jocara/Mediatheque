using MonCarnetDeVoyage.ViewModels;

namespace MonCarnetDeVoyage.Views;

public partial class EtapesPage : ContentPage
{
    private readonly EtapesViewModel _viewModel;

    public EtapesPage(EtapesViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.LoadEtapesCommand.ExecuteAsync(null);
    }
}
