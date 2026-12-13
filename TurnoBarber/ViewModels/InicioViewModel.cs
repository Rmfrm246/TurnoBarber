using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Devices.Sensors;
using TurnoBarber.Services;
using TurnoBarber.Views;

namespace TurnoBarber.ViewModels;

// ViewModel de la pantalla de inicio
// Enseña el saludo, la próxima cita (sacada de la API) y la distancia a la barbería con el GPS
public partial class InicioViewModel : BaseViewModel
{
    // Aquí va la ubicación de la barbería, esto es un ejemplo en Santo Domingo
    // Cámbialo por la latitud y longitud de una barbería de verdad si quieres
    private const double LatitudDeLaBarberia = 18.4719;
    private const double LongitudDeLaBarberia = -69.8923;

    private readonly AuthService elAuth;
    private readonly ApiService laApi;
    private readonly SensorService losSensores;

    public InicioViewModel(AuthService authService, ApiService apiService, SensorService sensorService)
    {
        elAuth = authService;
        laApi = apiService;
        losSensores = sensorService;
    }

    [ObservableProperty]
    private string saludo = "Klk";

    [ObservableProperty]
    private string laProximaCita = "Buscando tus citas...";

    [ObservableProperty]
    private string cuantoFalta = "Toca el botón pa saber qué tan lejos estás de la barbería";

    // Se llama cada vez que la pantalla aparece (desde InicioPage.xaml.cs)
    [RelayCommand]
    private async Task CargarAsync()
    {
        var elQueEntro = elAuth.QuienEstaDentro;
        if (elQueEntro is null)
        {
            // Si por alguna razón nadie está logueado lo mandamos pa el login
            await Shell.Current.GoToAsync("//login");
            return;
        }

        // Sacamos el primer nombre nada más pa que el saludo quede más natural
        string primerNombre = elQueEntro.Nombre.Split(' ', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault() ?? elQueEntro.Nombre;
        Saludo = $"Klk, {primerNombre}";

        try
        {
            TaOcupao = true;

            var misCitas = await laApi.TraerMisCitasAsync(elQueEntro.Id.ToString());

            // Buscamos la primera cita de hoy pa delante
            string hoyEnTexto = DateTime.Today.ToString("yyyy-MM-dd");
            var laQueViene = misCitas.FirstOrDefault(c => string.CompareOrdinal(c.Fecha, hoyEnTexto) >= 0);

            LaProximaCita = laQueViene is null
                ? "No tienes citas pendientes, ¿qué esperas pa reservar?"
                : $"{laQueViene.Servicio} con {laQueViene.Barbero}\n{laQueViene.CuandoEs}";
        }
        catch (Exception ex)
        {
            // Aquí no sacamos alerta pa no molestar, nada más lo ponemos en el texto
            LaProximaCita = ExplicarElLio(ex);
        }
        finally
        {
            TaOcupao = false;
        }
    }

    // Usa el GPS pa calcular cuántos kilómetros hay hasta la barbería
    [RelayCommand]
    private async Task CalcularDistanciaAsync()
    {
        try
        {
            TaOcupao = true;
            CuantoFalta = "Buscando tu ubicación...";

            Location dondeEstoy = await losSensores.DondeEstoyAsync();
            var laBarberia = new Location(LatitudDeLaBarberia, LongitudDeLaBarberia);

            double kilometros = SensorService.CuantosKmHay(dondeEstoy, laBarberia);

            CuantoFalta = kilometros < 1
                ? $"Estás ahí mismito, a {kilometros * 1000:N0} metros"
                : $"Estás a {kilometros:N1} km de la barbería";
        }
        catch (Exception ex)
        {
            CuantoFalta = "No se pudo calcular la distancia";
            await AvisarAsync("GPS", ExplicarElLio(ex));
        }
        finally
        {
            TaOcupao = false;
        }
    }

    // Abre la app de mapas del teléfono apuntando a la barbería
    [RelayCommand]
    private async Task AbrirMapaAsync()
    {
        try
        {
            var laBarberia = new Location(LatitudDeLaBarberia, LongitudDeLaBarberia);
            await Map.Default.OpenAsync(laBarberia, new MapLaunchOptions { Name = "Barbería TurnoBarber" });
        }
        catch (Exception ex)
        {
            await AvisarAsync("Mapa", ExplicarElLio(ex));
        }
    }

    [RelayCommand]
    private Task ReservarAsync()
    {
        return Shell.Current.GoToAsync(nameof(ReservarPage));
    }

    [RelayCommand]
    private async Task SalirmeAsync()
    {
        bool seVa = await PreguntarAsync("Cerrar sesión", "¿Seguro que te quieres salir?");
        if (!seVa)
            return;

        elAuth.Salirse();
        await Shell.Current.GoToAsync("//login");
    }
}
