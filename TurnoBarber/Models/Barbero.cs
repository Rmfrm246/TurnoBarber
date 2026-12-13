using SQLite;

namespace TurnoBarber.Models;

// Tabla de los barberos que trabajan en la barbería
// Un barbero puede tener muchos cortes en el historial (relación 1 a muchos)
[Table("Barberos")]
public class Barbero
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    // El nombre o apodo del barbero, como le dicen en el barrio
    [NotNull, MaxLength(60)]
    public string Nombre { get; set; } = string.Empty;
}
