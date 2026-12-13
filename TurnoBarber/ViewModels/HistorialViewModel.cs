using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TurnoBarber.Models;
using TurnoBarber.Repositories;
using TurnoBarber.Services;

namespace TurnoBarber.ViewModels;

// ViewModel del historial de cortes
// Aquí está el CRUD completo de SQLite y también la cámara pa tirarle foto al corte
public partial class HistorialViewModel : BaseViewModel
{
    private readonly AuthService elAuth;
    private readonly HistorialRepository elHistorial;
    private readonly CatalogoRepository elCatalogo;
    private readonly SensorService losSensores;

    // Si es 0 estamos creando uno nuevo, si es otro número estamos editando ese corte
    private int idQueEstoyEditando;

    public HistorialViewModel(AuthService authService, HistorialRepository historialRepository,
                              CatalogoRepository catalogoRepository, SensorService sensorService)
    {
        elAuth = authService;
        elHistorial = historialRepository;
        elCatalogo = catalogoRepository;
        losSensores = sensorService;
    }

    public ObservableCollection<HistorialCorte> LosCortes { get; } = new();
    public ObservableCollection<Barbero> LosBarberos { get; } = new();
    public ObservableCollection<Servicio> LosServicios { get; } = new();

    [ObservableProperty]
    private Barbero? barberoElegido;

    [ObservableProperty]
    private Servicio? servicioElegido;

    [ObservableProperty]
    private DateTime? elDia = DateTime.Today;

    [ObservableProperty]
    private string notica = string.Empty;

    // Cuando cambia la ruta de la foto avisamos también que cambió TieneFoto
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TieneFoto))]
    private string rutaDeLaFoto = string.Empty;

    public bool TieneFoto => !string.IsNullOrEmpty(RutaDeLaFoto);

    [ObservableProperty]
    private string textoDelBoton = "Guardar corte";

    [ObservableProperty]
    private string mensajeDeLio = string.Empty;

    // Hoy es el máximo, no se puede guardar un corte del futuro
    public DateTime Hoy => DateTime.Today;

    // LEER: carga los Picker y la lista de cortes
    [RelayCommand]
    private async Task CargarAsync()
    {
        var elQueEntro = elAuth.QuienEstaDentro;
        if (elQueEntro is null)
            return;

        try
        {
            TaOcupao = true;

            if (LosBarberos.Count == 0)
            {
                foreach (var barbero in await elCatalogo.TraerBarberosAsync())
                    LosBarberos.Add(barbero);
            }

            if (LosServicios.Count == 0)
            {
                foreach (var servicio in await elCatalogo.TraerServiciosAsync())
                    LosServicios.Add(servicio);
            }

            LosCortes.Clear();
            foreach (var corte in await elHistorial.TraerLosCortesAsync(elQueEntro.Id))
                LosCortes.Add(corte);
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

    // Abre la cámara pa tirarle una foto al corte
    [RelayCommand]
    private async Task TirarFotoAsync()
    {
        try
        {
            string? laRuta = await losSensores.TirarFotoAsync();
            if (laRuta is not null)
                RutaDeLaFoto = laRuta;
        }
        catch (Exception ex)
        {
            await AvisarAsync("Cámara", ExplicarElLio(ex));
        }
    }

    // CREAR o EDITAR: guarda el corte en SQLite
    [RelayCommand]
    private async Task GuardarAsync()
    {
        MensajeDeLio = string.Empty;

        var elQueEntro = elAuth.QuienEstaDentro;
        if (elQueEntro is null)
            return;

        // Validaciones del formulario
        if (BarberoElegido is null)
        {
            MensajeDeLio = "Elige quién te peló";
            return;
        }

        if (ServicioElegido is null)
        {
            MensajeDeLio = "Elige qué te hiciste";
            return;
        }

        if (ElDia is null || ElDia.Value.Date > DateTime.Today)
        {
            MensajeDeLio = "La fecha no puede ser del futuro";
            return;
        }

        var elCorte = new HistorialCorte
        {
            Id = idQueEstoyEditando,
            UsuarioId = elQueEntro.Id,
            BarberoId = BarberoElegido.Id,
            ServicioId = ServicioElegido.Id,
            Fecha = ElDia.Value.Date,
            Nota = Notica.Trim(),
            RutaFoto = RutaDeLaFoto
        };

        try
        {
            TaOcupao = true;

            bool eraNuevo = idQueEstoyEditando == 0;
            await elHistorial.GuardarAsync(elCorte);

            LimpiarElFormulario();
            await CargarAsync();

            await AvisarAsync("Tato", eraNuevo ? "El corte se guardó en tu historial" : "El corte se actualizó");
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

    // Sube los datos del corte al formulario pa poder editarlo
    [RelayCommand]
    private void Editar(HistorialCorte elCorte)
    {
        idQueEstoyEditando = elCorte.Id;
        BarberoElegido = LosBarberos.FirstOrDefault(b => b.Id == elCorte.BarberoId);
        ServicioElegido = LosServicios.FirstOrDefault(s => s.Id == elCorte.ServicioId);
        ElDia = elCorte.Fecha;
        Notica = elCorte.Nota;
        RutaDeLaFoto = elCorte.RutaFoto;
        TextoDelBoton = "Guardar cambios";
        MensajeDeLio = "Estás editando un corte, sube pa arriba pa cambiarlo";
    }

    // BORRAR: elimina el corte de SQLite después de preguntar
    [RelayCommand]
    private async Task BorrarAsync(HistorialCorte elCorte)
    {
        bool vaPaEso = await PreguntarAsync("Borrar corte", $"¿Seguro que quieres borrar el corte del {elCorte.FechaBonita}?");
        if (!vaPaEso)
            return;

        try
        {
            TaOcupao = true;
            await elHistorial.BorrarAsync(elCorte);
            LosCortes.Remove(elCorte);

            // Si estaba editando ese mismo corte limpiamos el formulario
            if (idQueEstoyEditando == elCorte.Id)
                LimpiarElFormulario();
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
    private void Limpiar()
    {
        LimpiarElFormulario();
    }

    // Deja el formulario en blanco como si fuera nuevo
    private void LimpiarElFormulario()
    {
        idQueEstoyEditando = 0;
        BarberoElegido = null;
        ServicioElegido = null;
        ElDia = DateTime.Today;
        Notica = string.Empty;
        RutaDeLaFoto = string.Empty;
        TextoDelBoton = "Guardar corte";
        MensajeDeLio = string.Empty;
    }
}
