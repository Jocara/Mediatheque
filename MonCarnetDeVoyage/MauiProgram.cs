using Microsoft.Extensions.Logging;
using MonCarnetDeVoyage.Services;
using MonCarnetDeVoyage.ViewModels;
using MonCarnetDeVoyage.Views;

namespace MonCarnetDeVoyage;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMaui()
            .UseMauiMaps()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        // Services
        builder.Services.AddSingleton<IVoyageService, VoyageService>();
        builder.Services.AddSingleton<IEtapeService, EtapeService>();

        // ViewModels
        builder.Services.AddSingleton<VoyagesViewModel>();
        builder.Services.AddTransient<VoyageDetailViewModel>();
        builder.Services.AddTransient<EtapesViewModel>();
        builder.Services.AddTransient<EtapeDetailViewModel>();
        builder.Services.AddTransient<MapViewModel>();

        // Views
        builder.Services.AddSingleton<VoyagesPage>();
        builder.Services.AddTransient<VoyageDetailPage>();
        builder.Services.AddTransient<EtapesPage>();
        builder.Services.AddTransient<EtapeDetailPage>();
        builder.Services.AddTransient<MapPage>();
        builder.Services.AddSingleton<AppShell>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
