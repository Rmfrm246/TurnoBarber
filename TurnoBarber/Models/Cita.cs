using System.Globalization;
using System.Text.Json.Serialization;

namespace TurnoBarber.Models;

// Este modelo es el de las citas que van pa la API REST (MockAPI)
// No se guarda en SQLite, vive en internet y se maneja con GET, POST, PUT y DELETE
// Los JsonPropertyName son pa que los nombres cuadren con los campos de la API
public class Cita
{
    // El id lo pone la API sola cuando hacemos el POST
    // Si está vacío no lo mandamos pa que la API no se confunda
    [JsonPropertyName("id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Id { get; set; }

    // Lo guardamos como texto porque así MockAPI no da lío con los tipos
    [JsonPropertyName("usuarioId")]
    public string UsuarioId { get; set; } = string.Empty;

    // El nombre del cliente, pa que el barbero sepa de quién es la cita sin buscar el id
    [JsonPropertyName("cliente")]
    public string Cliente { get; set; } = string.Empty;

    [JsonPropertyName("barbero")]
    public string Barbero { get; set; } = string.Empty;

    [JsonPropertyName("servicio")]
    public string Servicio { get; set; } = string.Empty;

    // La fecha va en formato yyyy-MM-dd, ejemplo 2026-12-20
    [JsonPropertyName("fecha")]
    public string Fecha { get; set; } = string.Empty;

    // La hora va en formato de 24 horas, ejemplo 14:30
    [JsonPropertyName("hora")]
    public string Hora { get; set; } = string.Empty;

    [JsonPropertyName("nota")]
    public string Nota { get; set; } = string.Empty;

    // Pendiente, Completada o lo que uno quiera
    [JsonPropertyName("estado")]
    public string Estado { get; set; } = "Pendiente";

    // Pa saber si todavía falta pelarlo, así el panel del barbero esconde el botón de completar
    [JsonIgnore]
    public bool EstaPendiente => Estado != "Completada";

    // Si la cita vieja no tiene cliente guardado ponemos un texto pa que no salga vacío
    [JsonIgnore]
    public string ClienteParaMostrar => string.IsNullOrWhiteSpace(Cliente) ? "Cliente sin nombre" : Cliente;

    // Esto no viaja a la API, es nada más pa enseñar la fecha bonita en pantalla
    // Convierte 2026-12-20 y 14:30 en algo como "20/12/2026 a las 2:30 p. m."
    [JsonIgnore]
    public string CuandoEs
    {
        get
        {
            string elDia = Fecha;
            string laHora = Hora;

            if (DateTime.TryParseExact(Fecha, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var diaConvertio))
                elDia = diaConvertio.ToString("dd/MM/yyyy");

            if (TimeSpan.TryParseExact(Hora, @"hh\:mm", CultureInfo.InvariantCulture, out var horaConvertia))
                laHora = DateTime.Today.Add(horaConvertia).ToString("h:mm tt", new CultureInfo("es-DO"));

            return $"{elDia} a las {laHora}";
        }
    }
}
