using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TurnoBarber.Models;
using TurnoBarber.Services;

namespace TurnoBarber.ViewModels;

// ViewModel del panel de citas del barbero
// Aquí el barbero ve las citas de TODOS los clientes (GET), las marca como completadas (PUT)
// y las puede cancelar (DELETE)
public partial class PanelCitasViewModel : BaseViewModel
{
    private readonly AuthService elAuth;
    private readonly ApiService laApi;

    // Aquí guardamos todas las citas que llegaron de la API
    // y en la lista de abajo ponemos nada más las que pasan el filtro
    private List<Cita> todasLasCitas = new();

    public PanelCitasViewModel(AuthService authService, ApiService apiService)
    {
        elAuth = authService;
        laApi = apiService;
    }

    public ObservableCollection<Cita> LasCitas { get; } = new();

    [ObservableProperty]
    private bool taRefrescando;

    // El switch de arriba pa ver nada más las que faltan por pelar
    [ObservableProperty]
    private bool soloPendientes = true;

    [ObservableProperty]
    private string elResumen = "Cargando citas...";

    // El Toolkit llama este método solito cada vez que el switch cambia
    partial void OnSoloPendientesChanged(bool value)
    {
        AplicarElFiltro();
    }

    // GET: trae todas las citas de la API
    [RelayCommand]
    private async Task CargarAsync()
    {
        // Por si acaso alguien que no es barbero llega hasta aquí
        if (elAuth.QuienEstaDentro?.EsBarbero != true)
        {
            await Shell.Current.GoToAsync("//login");
            return;
        }

        try
        {
            TaOcupao = true;
            todasLasCitas = await laApi.TraerTodasLasCitasAsync();
            AplicarElFiltro();
        }
        catch (Exception ex)
        {
            ElResumen = "No se pudieron cargar las citas";
            await AvisarAsync("Error", ExplicarElLio(ex));
        }
        finally
        {
            TaOcupao = false;
            TaRefrescando = false;
        }
    }

    // PUT: marca la cita como completada, o sea que ya el cliente se peló
    [RelayCommand]
    private async Task CompletarAsync(Cita laCita)
    {
        string estadoViejo = laCita.Estado;

        try
        {
            TaOcupao = true;
            laCita.Estado = "Completada";
            await laApi.ActualizarCitaAsync(laCita);
            AplicarElFiltro();
        }
        catch (Exception ex)
        {
            // Si falló dejamos el estado como estaba
            laCita.Estado = estadoViejo;
            await AvisarAsync("Error", ExplicarElLio(ex));
        }
        finally
        {
            TaOcupao = false;
        }
    }

    // DELETE: el barbero cancela la cita
    [RelayCommand]
    private async Task CancelarAsync(Cita laCita)
    {
        if (string.IsNullOrEmpty(laCita.Id))
            return;

        bool vaPaEso = await PreguntarAsync("Cancelar cita", $"¿Seguro que quieres cancelar la cita de {laCita.ClienteParaMostrar}?");
        if (!vaPaEso)
            return;

        try
        {
            TaOcupao = true;
            await laApi.BorrarCitaAsync(laCita.Id);
            todasLasCitas.Remove(laCita);
            AplicarElFiltro();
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
    private async Task SalirmeAsync()
    {
        bool seVa = await PreguntarAsync("Cerrar sesión", "¿Seguro que te quieres salir del panel?");
        if (!seVa)
            return;

        elAuth.Salirse();
        await Shell.Current.GoToAsync("//login");
    }

    // Vuelve a llenar la lista según el switch y actualiza el resumen de arriba
    private void AplicarElFiltro()
    {
        var lasQueVan = SoloPendientes
            ? todasLasCitas.Where(c => c.EstaPendiente)
            : todasLasCitas;

        LasCitas.Clear();
        foreach (var cita in lasQueVan)
            LasCitas.Add(cita);

        int pendientes = todasLasCitas.Count(c => c.EstaPendiente);
        int completadas = todasLasCitas.Count - pendientes;
        string hoyEnTexto = DateTime.Today.ToString("yyyy-MM-dd");
        int deHoy = todasLasCitas.Count(c => c.Fecha == hoyEnTexto && c.EstaPendiente);

        ElResumen = $"Hoy: {deHoy}   Pendientes: {pendientes}   Completadas: {completadas}";
    }
}
