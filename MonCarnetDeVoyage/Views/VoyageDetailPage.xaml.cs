using MonCarnetDeVoyage.ViewModels;

namespace MonCarnetDeVoyage.Views;

public partial class VoyageDetailPage : ContentPage
{
    private readonly VoyageDetailViewModel _viewModel;

    public VoyageDetailPage(VoyageDetailViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;
    }

    protected override void OnNavigatedTo(NavigatedToEventArgs args)
    {
        base.OnNavigatedTo(args);
        if (_viewModel.VoyageId == 0)
            _viewModel.ResetForNew();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.RefreshEtapesCountAsync();
    }
}
