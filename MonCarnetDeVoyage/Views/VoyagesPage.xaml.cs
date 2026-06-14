using MonCarnetDeVoyage.Models;
using MonCarnetDeVoyage.ViewModels;

namespace MonCarnetDeVoyage.Views;

public partial class VoyagesPage : ContentPage
{
    private readonly VoyagesViewModel _viewModel;

    public VoyagesPage(VoyagesViewModel viewModel)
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

    private void OnFilterClicked(object sender, EventArgs e)
    {
        if (sender is not Button clickedButton) return;

        FilterTous.BackgroundColor = Color.FromArgb("#2A2A2A");
        FilterTous.TextColor = Color.FromArgb("#B3B3B3");
        FilterPlanifie.BackgroundColor = Color.FromArgb("#2A2A2A");
        FilterPlanifie.TextColor = Color.FromArgb("#B3B3B3");
        FilterEnCours.BackgroundColor = Color.FromArgb("#2A2A2A");
        FilterEnCours.TextColor = Color.FromArgb("#B3B3B3");
        FilterTermine.BackgroundColor = Color.FromArgb("#2A2A2A");
        FilterTermine.TextColor = Color.FromArgb("#B3B3B3");

        clickedButton.BackgroundColor = Color.FromArgb("#2ECC71");
        clickedButton.TextColor = Colors.White;

        _viewModel.SelectedFilter = clickedButton.Text;
    }

    private async void OnEtapesTapped(object sender, TappedEventArgs e)
    {
        if ((sender as BindableObject)?.BindingContext is Voyage voyage)
            await Shell.Current.GoToAsync(
                $"EtapesPage?voyageId={voyage.Id}&voyageTitle={Uri.EscapeDataString(voyage.Title)}");
    }

    private async void OnMapTapped(object sender, TappedEventArgs e)
    {
        if ((sender as BindableObject)?.BindingContext is Voyage voyage)
            await Shell.Current.GoToAsync(
                $"MapPage?voyageId={voyage.Id}&voyageTitle={Uri.EscapeDataString(voyage.Title)}");
    }
}
