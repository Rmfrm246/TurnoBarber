using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Maui.ApplicationModel;
using TurnoBarber.Models;
using TurnoBarber.Repositories;
using TurnoBarber.Services;

namespace TurnoBarber.ViewModels;

// ViewModel de la lista de clientes del panel del barbero
// Los clientes salen de SQLite y el conteo de citas sale de la API
// Desde aquí el barbero le puede escribir por WhatsApp al cliente o borrarlo
public partial class ClientesViewModel : BaseViewModel
{
    private readonly UsuarioRepository repoUsuarios;
    private readonly ApiService laApi;

    public ClientesViewModel(UsuarioRepository usuarioRepository, ApiService apiService)
    {
        repoUsuarios = usuarioRepository;
        laApi = apiService;
    }

    public ObservableCollection<ClienteConCitas> LosClientes { get; } = new();

    // Pa el RefreshView, cuando el barbero jala la lista pa abajo
    [ObservableProperty]
    private bool taRefrescando;

    [ObservableProperty]
    private string elTotal = "Cargando clientes...";

    [ObservableProperty]
    private string loQueBusco = string.Empty;

    // Guardamos la lista completa pa poder buscar sin volver a leer la base de datos
    private List<ClienteConCitas> todosLosClientes = new();

    // Cada vez que se escribe en el buscador se filtra la lista
    partial void OnLoQueBuscoChanged(string value)
    {
        AplicarLaBusqueda();
    }

    [RelayCommand]
    private async Task CargarAsync()
    {
        try
        {
            TaOcupao = true;

            var losUsuarios = await repoUsuarios.TraerClientesAsync();

            // Tratamos de contar las citas de cada cliente con la API
            // si no hay internet no pasa nada, la lista de clientes sale igual
            List<Cita>? lasCitas = null;
            try
            {
                lasCitas = await laApi.TraerTodasLasCitasAsync();
            }
            catch
            {
                lasCitas = null;
            }

            todosLosClientes = losUsuarios.Select(u =>
            {
                string elId = u.Id.ToString();
                var lasDeEl = lasCitas?.Where(c => c.UsuarioId == elId).ToList();

                return new ClienteConCitas
                {
                    ElCliente = u,
                    CuantasCitas = lasDeEl?.Count ?? -1,
                    CitasPendientes = lasDeEl?.Count(c => c.EstaPendiente) ?? 0
                };
            }).ToList();

            AplicarLaBusqueda();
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

    // Abre WhatsApp con un mensajito ya escrito pa el cliente
    [RelayCommand]
    private async Task EscribirleAsync(ClienteConCitas elCliente)
    {
        if (!elCliente.TieneTelefono)
        {
            await AvisarAsync("Sin teléfono", "Este cliente no puso su número cuando se registró");
            return;
        }

        try
        {
            // Dejamos nada más los números y le ponemos el 1 delante, que es el código de RD
            string soloNumeros = new string(elCliente.ElCliente.Telefono.Where(char.IsDigit).ToArray());
            if (soloNumeros.Length == 10)
                soloNumeros = "1" + soloNumeros;

            string elMensaje = Uri.EscapeDataString($"Klk {elCliente.Nombre}, te escribimos de la barbería TurnoBarber");
            await Launcher.Default.OpenAsync(new Uri($"https://wa.me/{soloNumeros}?text={elMensaje}"));
        }
        catch (Exception ex)
        {
            await AvisarAsync("WhatsApp", ExplicarElLio(ex));
        }
    }

    // Borra el cliente de SQLite junto con su historial
    [RelayCommand]
    private async Task BorrarAsync(ClienteConCitas elCliente)
    {
        bool vaPaEso = await PreguntarAsync("Borrar cliente",
            $"¿Seguro que quieres borrar a {elCliente.Nombre}? También se borra su historial de cortes");
        if (!vaPaEso)
            return;

        try
        {
            TaOcupao = true;
            await repoUsuarios.BorrarClienteAsync(elCliente.ElCliente);
            todosLosClientes.Remove(elCliente);
            AplicarLaBusqueda();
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

    // Filtra por nombre o correo según lo que se escribió en el buscador
    private void AplicarLaBusqueda()
    {
        string texto = LoQueBusco.Trim();

        var losQueVan = string.IsNullOrEmpty(texto)
            ? todosLosClientes
            : todosLosClientes.Where(c =>
                  c.Nombre.Contains(texto, StringComparison.OrdinalIgnoreCase) ||
                  c.Correo.Contains(texto, StringComparison.OrdinalIgnoreCase)).ToList();

        LosClientes.Clear();
        foreach (var cliente in losQueVan)
            LosClientes.Add(cliente);

        ElTotal = $"{todosLosClientes.Count} clientes registrados";
    }
}
