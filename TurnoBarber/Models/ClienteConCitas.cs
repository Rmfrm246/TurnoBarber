namespace TurnoBarber.Models;

// Esta clase no es una tabla, es nada más pa enseñar los clientes en el panel del barbero
// Junta los datos del cliente (de SQLite) con cuántas citas tiene (de la API)
public class ClienteConCitas
{
    public Usuario ElCliente { get; set; } = new();

    // Si es -1 es porque no se pudo hablar con la API pa contarlas
    public int CuantasCitas { get; set; }

    public int CitasPendientes { get; set; }

    public string Nombre => ElCliente.Nombre;

    public string Correo => ElCliente.Correo;

    public bool TieneTelefono => !string.IsNullOrWhiteSpace(ElCliente.Telefono);

    public string TelefonoParaMostrar => TieneTelefono ? $"Tel: {ElCliente.Telefono}" : "Sin teléfono";

    public string ResumenDeCitas => CuantasCitas < 0
        ? "No se pudieron contar las citas, revisa el internet"
        : $"{CuantasCitas} citas en total, {CitasPendientes} pendientes";
}
