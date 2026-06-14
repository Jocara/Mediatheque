using MonCarnetDeVoyage.ViewModels;

namespace MonCarnetDeVoyage.Views;

public partial class EtapeDetailPage : ContentPage
{
    public EtapeDetailPage(EtapeDetailViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
