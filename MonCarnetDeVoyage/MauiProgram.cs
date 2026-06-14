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
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        // Services
        builder.Services.AddSingleton<IVoyageService, VoyageService>();

        // ViewModels
        builder.Services.AddSingleton<VoyagesViewModel>();
        builder.Services.AddTransient<VoyageDetailViewModel>();

        // Views
        builder.Services.AddSingleton<VoyagesPage>();
        builder.Services.AddTransient<VoyageDetailPage>();
        builder.Services.AddSingleton<AppShell>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
