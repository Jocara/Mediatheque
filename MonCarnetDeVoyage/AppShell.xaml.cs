using MonCarnetDeVoyage.Views;

namespace MonCarnetDeVoyage;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        Routing.RegisterRoute(nameof(VoyageDetailPage), typeof(VoyageDetailPage));
        Routing.RegisterRoute("etapes", typeof(EtapesPage));
        Routing.RegisterRoute("etapedetail", typeof(EtapeDetailPage));
        Routing.RegisterRoute("map", typeof(MapPage));
    }
}
