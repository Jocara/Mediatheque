using MonCarnetDeVoyage.Models;
using MonCarnetDeVoyage.ViewModels;

namespace MonCarnetDeVoyage.Views;

public partial class EtapeDetailPage : ContentPage
{
    private readonly EtapeDetailViewModel _viewModel;

    public EtapeDetailPage(EtapeDetailViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    private void OnMoodTapped(object sender, TappedEventArgs e)
    {
        if (e.Parameter is string moodStr && Enum.TryParse<Mood>(moodStr, out var mood))
        {
            _viewModel.SelectedMood = mood;
        }
    }
}
