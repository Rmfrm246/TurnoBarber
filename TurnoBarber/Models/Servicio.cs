using SQLite;

namespace TurnoBarber.Models;

// Tabla de los servicios que ofrece la barbería: corte, barba, cerquillo y así
// Un servicio también puede estar en muchos cortes del historial (1 a muchos)
[Table("Servicios")]
public class Servicio
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    // El nombre del servicio, ejemplo "Corte + barba"
    [NotNull, MaxLength(60)]
    public string Nombre { get; set; } = string.Empty;

    // Lo que cuesta en pesos dominicanos
    public double Precio { get; set; }

    // Esto no se guarda en la base de datos, es nada más pa mostrarlo bonito en el Picker
    // Sale algo como "Corte clásico - RD$300"
    [Ignore]
    public string Descripcion => $"{Nombre} - RD${Precio:N0}";
}
