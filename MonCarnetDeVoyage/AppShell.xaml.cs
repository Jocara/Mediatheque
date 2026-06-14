using MonCarnetDeVoyage.Views;

namespace MonCarnetDeVoyage;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        Routing.RegisterRoute(nameof(VoyageDetailPage), typeof(VoyageDetailPage));
        Routing.RegisterRoute(nameof(EtapesPage), typeof(EtapesPage));
        Routing.RegisterRoute(nameof(EtapeDetailPage), typeof(EtapeDetailPage));
        Routing.RegisterRoute(nameof(MapPage), typeof(MapPage));
    }
}
