using Microsoft.Extensions.Logging;
using TurnoBarber.Data;
using TurnoBarber.Repositories;
using TurnoBarber.Services;
using TurnoBarber.ViewModels;
using TurnoBarber.Views;

namespace TurnoBarber;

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

        // Aquí se registra todo en la inyección de dependencias
        // Así cada pantalla recibe su ViewModel y cada ViewModel sus servicios sin hacer new a mano

        // Base de datos y repositorios: Singleton, o sea una sola instancia pa toda la app
        builder.Services.AddSingleton<BaseDatos>();
        builder.Services.AddSingleton<UsuarioRepository>();
        builder.Services.AddSingleton<CatalogoRepository>();
        builder.Services.AddSingleton<HistorialRepository>();

        // Servicios: también Singleton, el AuthService tiene que recordar quién entró
        builder.Services.AddSingleton<AuthService>();
        builder.Services.AddSingleton<ApiService>();
        builder.Services.AddSingleton<SensorService>();

        // ViewModels y pantallas: Transient, se crea uno nuevo cada vez que se abre
        builder.Services.AddTransient<LoginViewModel>();
        builder.Services.AddTransient<RegistroViewModel>();
        builder.Services.AddTransient<InicioViewModel>();
        builder.Services.AddTransient<ReservarViewModel>();
        builder.Services.AddTransient<MisCitasViewModel>();
        builder.Services.AddTransient<HistorialViewModel>();
        builder.Services.AddTransient<PanelCitasViewModel>();
        builder.Services.AddTransient<ClientesViewModel>();

        builder.Services.AddTransient<LoginPage>();
        builder.Services.AddTransient<RegistroPage>();
        builder.Services.AddTransient<InicioPage>();
        builder.Services.AddTransient<ReservarPage>();
        builder.Services.AddTransient<MisCitasPage>();
        builder.Services.AddTransient<HistorialPage>();
        builder.Services.AddTransient<PanelCitasPage>();
        builder.Services.AddTransient<ClientesPage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
