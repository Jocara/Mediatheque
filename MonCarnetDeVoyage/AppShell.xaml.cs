using MonCarnetDeVoyage.Views;

namespace MonCarnetDeVoyage;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        Routing.RegisterRoute(nameof(VoyageDetailPage), typeof(VoyageDetailPage));
    }
}
