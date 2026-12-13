using System.Collections.ObjectModel;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TurnoBarber.Models;
using TurnoBarber.Repositories;
using TurnoBarber.Services;

namespace TurnoBarber.ViewModels;

// ViewModel de la pantalla de reservar
// Esta misma pantalla sirve pa crear una cita nueva (POST) y pa editar una que ya existe (PUT)
// IQueryAttributable es pa recibir la cita cuando venimos desde "Mis citas" a editar
public partial class ReservarViewModel : BaseViewModel, IQueryAttributable
{
    // La barbería trabaja de 8 de la mañana a 8 de la noche
    private static readonly TimeSpan AbreA = new(8, 0, 0);
    private static readonly TimeSpan CierraA = new(20, 0, 0);

    private readonly AuthService elAuth;
    private readonly ApiService laApi;
    private readonly CatalogoRepository elCatalogo;

    // Si esto no es null es porque estamos editando una cita
    private Cita? laCitaQueEstoyEditando;
    private bool yaCargue;

    public ReservarViewModel(AuthService authService, ApiService apiService, CatalogoRepository catalogoRepository)
    {
        elAuth = authService;
        laApi = apiService;
        elCatalogo = catalogoRepository;
    }

    public ObservableCollection<Barbero> LosBarberos { get; } = new();
    public ObservableCollection<Servicio> LosServicios { get; } = new();

    [ObservableProperty]
    private Barbero? barberoElegido;

    [ObservableProperty]
    private Servicio? servicioElegido;

    // En .NET 10 el DatePicker y el TimePicker usan valores que pueden ser null
    [ObservableProperty]
    private DateTime? elDia = DateTime.Today;

    [ObservableProperty]
    private TimeSpan? laHora = new TimeSpan(9, 0, 0);

    [ObservableProperty]
    private string notica = string.Empty;

    [ObservableProperty]
    private string tituloPagina = "Reservar cita";

    [ObservableProperty]
    private string textoDelBoton = "Reservar";

    [ObservableProperty]
    private string mensajeDeLio = string.Empty;

    // Pa que el DatePicker no deje elegir días que ya pasaron
    public DateTime Hoy => DateTime.Today;

    // Este método lo llama Shell solito cuando navegamos con parámetros
    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("Cita", out var loQueLlego) && loQueLlego is Cita citaPaEditar)
        {
            laCitaQueEstoyEditando = citaPaEditar;
            TituloPagina = "Editar cita";
            TextoDelBoton = "Guardar cambios";
            Notica = citaPaEditar.Nota;

            if (DateTime.TryParseExact(citaPaEditar.Fecha, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var elDiaGuardado))
                ElDia = elDiaGuardado;

            if (TimeSpan.TryParseExact(citaPaEditar.Hora, @"hh\:mm", CultureInfo.InvariantCulture, out var laHoraGuardada))
                LaHora = laHoraGuardada;
        }
    }

    // Llena los Picker con los barberos y servicios de SQLite
    [RelayCommand]
    private async Task CargarAsync()
    {
        if (yaCargue)
            return;

        try
        {
            TaOcupao = true;

            LosBarberos.Clear();
            foreach (var barbero in await elCatalogo.TraerBarberosAsync())
                LosBarberos.Add(barbero);

            LosServicios.Clear();
            foreach (var servicio in await elCatalogo.TraerServiciosAsync())
                LosServicios.Add(servicio);

            // Si estamos editando, dejamos marcado el barbero y el servicio que tenía la cita
            if (laCitaQueEstoyEditando is not null)
            {
                BarberoElegido = LosBarberos.FirstOrDefault(b => b.Nombre == laCitaQueEstoyEditando.Barbero);
                ServicioElegido = LosServicios.FirstOrDefault(s => s.Nombre == laCitaQueEstoyEditando.Servicio);
            }

            yaCargue = true;
        }
        catch (Exception ex)
        {
            await AvisarAsync("Error", ExplicarElLio(ex));
        }
        finally
        {
            TaOcupao = false;
        }
    }

    [RelayCommand]
    private async Task GuardarCitaAsync()
    {
        MensajeDeLio = string.Empty;

        var elQueEntro = elAuth.QuienEstaDentro;
        if (elQueEntro is null)
        {
            await Shell.Current.GoToAsync("//login");
            return;
        }

        string? queEstaMal = RevisarElFormulario();
        if (queEstaMal is not null)
        {
            MensajeDeLio = queEstaMal;
            return;
        }

        // Armamos la cita con lo que eligió el usuario
        var laCita = new Cita
        {
            Id = laCitaQueEstoyEditando?.Id,
            UsuarioId = elQueEntro.Id.ToString(),
            Cliente = elQueEntro.Nombre,
            Barbero = BarberoElegido!.Nombre,
            Servicio = ServicioElegido!.Nombre,
            Fecha = ElDia!.Value.ToString("yyyy-MM-dd"),
            Hora = LaHora!.Value.ToString(@"hh\:mm"),
            Nota = Notica.Trim(),
            Estado = laCitaQueEstoyEditando?.Estado ?? "Pendiente"
        };

        try
        {
            TaOcupao = true;

            if (laCitaQueEstoyEditando is null)
            {
                await laApi.CrearCitaAsync(laCita);
                await AvisarAsync("Tato", "Tu cita quedó reservada");
            }
            else
            {
                await laApi.ActualizarCitaAsync(laCita);
                await AvisarAsync("Tato", "La cita se actualizó");
            }

            await Shell.Current.GoToAsync("..");
        }
        catch (Exception ex)
        {
            await AvisarAsync("Error", ExplicarElLio(ex));
        }
        finally
        {
            TaOcupao = false;
        }
    }

    // Validaciones del formulario de la cita
    private string? RevisarElFormulario()
    {
        if (BarberoElegido is null)
            return "Elige un barbero";

        if (ServicioElegido is null)
            return "Elige qué te vas a hacer";

        if (ElDia is null || LaHora is null)
            return "Elige el día y la hora";

        if (LaHora.Value < AbreA || LaHora.Value > CierraA)
            return "La barbería trabaja de 8:00 a. m. a 8:00 p. m.";

        DateTime cuandoEs = ElDia.Value.Date + LaHora.Value;
        if (cuandoEs < DateTime.Now)
            return "Esa hora ya pasó, elige otra";

        if (Notica.Length > 200)
            return "La nota es muy larga, máximo 200 letras";

        return null;
    }
}
