using GlobalAid.Services;
using GlobalAid.Shared.Services;
using GlobalAid.Shared.Helpers;
using GlobalAid.Shared.Locator;
using Microsoft.Extensions.Logging;

namespace GlobalAid
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                });

            // 1. Servicios base de MAUI
            builder.Services.AddSingleton<IFormFactor, FormFactor>();
            builder.Services.AddMauiBlazorWebView();

            // 2. Registro de tus Helpers y Capas (Sin Interfaz, directo como pediste)
            builder.Services.AddSingleton<GlobalAid.Shared.Interfaces.INavigationService, GlobalAid.Shared.Helpers.NavigationService>();            // 3. Registro de ViewModels para que el contenedor los pueda crear con dependencias
            builder.Services.AddTransient<GlobalAid.Shared.ViewModels.LoginVModel>();

#if DEBUG
            builder.Services.AddBlazorWebViewDeveloperTools();
            builder.Logging.AddDebug();
#endif

            var app = builder.Build();

            // 4. PASO VITAL: Llenar el Locator de Shared con los servicios de MAUI
            // Esto permite que el VM en Shared encuentre la Navegacion
            Locator.Servidor = app.Services;

            return app;
        }
    }
}