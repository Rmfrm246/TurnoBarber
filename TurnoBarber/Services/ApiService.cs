using System.Net;
using System.Net.Http.Json;
using Microsoft.Maui.Networking;
using TurnoBarber.Models;

namespace TurnoBarber.Services;

// Este servicio es el que consume la API RESTful de MockAPI
// Aquí están los 4 métodos que pide el profe: GET, POST, PUT y DELETE
public class ApiService
{
    // OJO: aquí tienes que poner la URL de TU proyecto en mockapi.io
    // Se ve algo así: https://6759abcd1234.mockapi.io/api/v1/
    // No le borres la barrita del final
    private const string LaUrlDeLaApi = "https://6b1d8a977373e3cd83ed2fee.mockapi.io/api/v1/";

    private readonly HttpClient elCliente;

    public ApiService()
    {
        elCliente = new HttpClient
        {
            BaseAddress = new Uri(LaUrlDeLaApi),
            // Si la API dura más de 15 segundos sin responder cortamos
            Timeout = TimeSpan.FromSeconds(15)
        };
    }

    // Antes de cada petición revisamos si hay internet usando el sensor de conectividad
    // Si no hay, tiramos un error con un mensaje claro pa enseñárselo al usuario
    private static void ChequearSiHayInternet()
    {
        if (Connectivity.Current.NetworkAccess != NetworkAccess.Internet)
            throw new InvalidOperationException("No hay internet, revisa el wifi o los datos y vuelve a intentar");
    }

    // GET: trae las citas de un usuario
    public async Task<List<Cita>> TraerMisCitasAsync(string usuarioId)
    {
        ChequearSiHayInternet();

        var respuesta = await elCliente.GetAsync($"citas?usuarioId={usuarioId}");

        // MockAPI devuelve 404 cuando el filtro no encuentra nada, eso no es error
        // eso nada más quiere decir que la lista está vacía
        if (respuesta.StatusCode == HttpStatusCode.NotFound)
            return new List<Cita>();

        respuesta.EnsureSuccessStatusCode();

        var lasCitas = await respuesta.Content.ReadFromJsonAsync<List<Cita>>() ?? new List<Cita>();

        // MockAPI busca por parecido, o sea que usuarioId=1 también trae el 11 y el 12
        // por eso filtramos otra vez aquí pa quedarnos nada más con las del usuario exacto
        return lasCitas.Where(c => c.UsuarioId == usuarioId)
                       .OrderBy(c => c.Fecha)
                       .ThenBy(c => c.Hora)
                       .ToList();
    }

    // GET: trae TODAS las citas de todos los clientes, esto lo usa el panel del barbero
    public async Task<List<Cita>> TraerTodasLasCitasAsync()
    {
        ChequearSiHayInternet();

        var respuesta = await elCliente.GetAsync("citas");

        // Igual que arriba, si no hay ninguna MockAPI puede devolver 404
        if (respuesta.StatusCode == HttpStatusCode.NotFound)
            return new List<Cita>();

        respuesta.EnsureSuccessStatusCode();

        var lasCitas = await respuesta.Content.ReadFromJsonAsync<List<Cita>>() ?? new List<Cita>();
        return lasCitas.OrderBy(c => c.Fecha).ThenBy(c => c.Hora).ToList();
    }

    // POST: crea una cita nueva y devuelve la cita con el id que le puso la API
    public async Task<Cita> CrearCitaAsync(Cita laCita)
    {
        ChequearSiHayInternet();

        var respuesta = await elCliente.PostAsJsonAsync("citas", laCita);
        respuesta.EnsureSuccessStatusCode();

        return await respuesta.Content.ReadFromJsonAsync<Cita>()
               ?? throw new InvalidOperationException("La API no devolvió la cita creada");
    }

    // PUT: actualiza una cita que ya existe usando su id
    public async Task ActualizarCitaAsync(Cita laCita)
    {
        ChequearSiHayInternet();

        if (string.IsNullOrEmpty(laCita.Id))
            throw new InvalidOperationException("Esa cita no tiene id, no se puede editar");

        var respuesta = await elCliente.PutAsJsonAsync($"citas/{laCita.Id}", laCita);
        respuesta.EnsureSuccessStatusCode();
    }

    // DELETE: borra (cancela) una cita
    public async Task BorrarCitaAsync(string idDeLaCita)
    {
        ChequearSiHayInternet();

        var respuesta = await elCliente.DeleteAsync($"citas/{idDeLaCita}");
        respuesta.EnsureSuccessStatusCode();
    }
}
