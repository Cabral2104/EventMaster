using EventMaster.Services;
using EventMaster.ViewModels;
using EventMaster.Views;
using Microsoft.Extensions.Logging;

namespace EventMaster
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
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

#if DEBUG
            builder.Logging.AddDebug();
#endif
            // Registro del servicio de base de datos como Singleton
            builder.Services.AddSingleton<LocalDbService>();

            // Registro de Servicios
            builder.Services.AddSingleton<LocalDbService>();

            // Registro de ViewModels
            builder.Services.AddTransient<EventosViewModel>();
            builder.Services.AddTransient<NuevoEventoViewModel>();

            // Registro de Views
            builder.Services.AddTransient<EventosPage>();
            builder.Services.AddTransient<NuevoEventoPage>();

            builder.Services.AddTransient<DetalleEventoViewModel>();
            builder.Services.AddTransient<DetalleEventoPage>();

            builder.Services.AddTransient<InvitadosViewModel>();
            builder.Services.AddTransient<InvitadosPage>();

            builder.Services.AddTransient<CronogramaViewModel>();
            builder.Services.AddTransient<CronogramaPage>();

            builder.Services.AddTransient<NuevaActividadViewModel>();
            builder.Services.AddTransient<NuevaActividadPage>();
            return builder.Build();
        }
    }
}
