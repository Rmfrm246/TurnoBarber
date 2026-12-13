using SQLite;

namespace TurnoBarber.Models;

// Esta tabla es el historial de cortes que se guarda en el teléfono (SQLite)
// Aquí es donde está el CRUD completo: crear, leer, editar y borrar
// Tiene relación con Usuario, Barbero y Servicio por medio de los Id
[Table("HistorialCortes")]
public class HistorialCorte
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    // De quién es este corte (relación con la tabla Usuarios)
    [Indexed]
    public int UsuarioId { get; set; }

    // Quién lo pelo (relación con la tabla Barberos)
    [Indexed]
    public int BarberoId { get; set; }

    // Qué se hizo (relación con la tabla Servicios)
    [Indexed]
    public int ServicioId { get; set; }

    // El día que se hizo el corte
    public DateTime Fecha { get; set; } = DateTime.Today;

    // Una notica pa acordarse, ejemplo "degradado bajito, el 1 a los lados"
    [MaxLength(250)]
    public string Nota { get; set; } = string.Empty;

    // La ruta donde se guardó la foto que se tiró con la cámara
    public string RutaFoto { get; set; } = string.Empty;

    // De aquí pa abajo nada se guarda en la base de datos
    // Son campos que llenamos nosotros pa enseñarlos en la lista
    [Ignore]
    public string NombreBarbero { get; set; } = string.Empty;

    [Ignore]
    public string NombreServicio { get; set; } = string.Empty;

    [Ignore]
    public bool TieneFoto => !string.IsNullOrEmpty(RutaFoto);

    [Ignore]
    public string FechaBonita => Fecha.ToString("dd/MM/yyyy");
}
