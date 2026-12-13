using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TurnoBarber.Models;
using TurnoBarber.Services;
using TurnoBarber.Views;

namespace TurnoBarber.ViewModels;

// ViewModel de la pantalla "Mis citas"
// Esta es la pantalla de la API: aquí se ve el GET, y desde aquí se edita (PUT) y se cancela (DELETE)
public partial class MisCitasViewModel : BaseViewModel
{
    private readonly AuthService elAuth;
    private readonly ApiService laApi;

    public MisCitasViewModel(AuthService authService, ApiService apiService)
    {
        elAuth = authService;
        laApi = apiService;
    }

    // La lista que se enseña en el CollectionView
    public ObservableCollection<Cita> MisCitas { get; } = new();

    // Pa el RefreshView, cuando uno jala la lista pa abajo
    [ObservableProperty]
    private bool taRefrescando;

    // GET: trae las citas de la API
    [RelayCommand]
    private async Task CargarAsync()
    {
        var elQueEntro = elAuth.QuienEstaDentro;
        if (elQueEntro is null)
            return;

        try
        {
            TaOcupao = true;

            var lasQueLlegaron = await laApi.TraerMisCitasAsync(elQueEntro.Id.ToString());

            MisCitas.Clear();
            foreach (var cita in lasQueLlegaron)
                MisCitas.Add(cita);
        }
        catch (Exception ex)
        {
            await AvisarAsync("Error", ExplicarElLio(ex));
        }
        finally
        {
            TaOcupao = false;
            TaRefrescando = false;
        }
    }

    // Manda la cita a la pantalla de reservar pa editarla
    [RelayCommand]
    private Task EditarAsync(Cita laCita)
    {
        var losParametros = new Dictionary<string, object> { { "Cita", laCita } };
        return Shell.Current.GoToAsync(nameof(ReservarPage), losParametros);
    }

    // DELETE: cancela la cita, pero primero pregunta pa que no la borre sin querer
    [RelayCommand]
    private async Task CancelarAsync(Cita laCita)
    {
        if (string.IsNullOrEmpty(laCita.Id))
            return;

        bool vaPaEso = await PreguntarAsync("Cancelar cita", $"¿Seguro que quieres cancelar la cita del {laCita.CuandoEs}?");
        if (!vaPaEso)
            return;

        try
        {
            TaOcupao = true;
            await laApi.BorrarCitaAsync(laCita.Id);
            MisCitas.Remove(laCita);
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
    private Task NuevaCitaAsync()
    {
        return Shell.Current.GoToAsync(nameof(ReservarPage));
    }
}
