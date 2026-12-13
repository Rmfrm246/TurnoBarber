using SQLite;

namespace TurnoBarber.Models;

// Esta es la tabla de los usuarios, o sea, la gente que se registra en la app
// Aquí se guarda el login local en SQLite, nada de internet pa esto
[Table("Usuarios")]
public class Usuario
{
    // El Id se pone solo, SQLite lo va subiendo de uno en uno
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    // El nombre del cliente, no puede quedar vacío
    [NotNull, MaxLength(80)]
    public string Nombre { get; set; } = string.Empty;

    // El correo es único, así que no se pueden registrar dos personas con el mismo
    [Unique, NotNull, MaxLength(120)]
    public string Correo { get; set; } = string.Empty;

    // El teléfono es opcional pero está bueno tenerlo pa que el barbero llame
    [MaxLength(20)]
    public string Telefono { get; set; } = string.Empty;

    // Ojo aquí, la contraseña NO se guarda tal cual, se guarda el hash SHA256
    // Así si alguien abre la base de datos no ve la clave de nadie
    [NotNull]
    public string ContrasenaHash { get; set; } = string.Empty;

    // Si esto está en true es el barbero (el administrador), si está en false es un cliente normal
    // SQLite agrega esta columna sola aunque la tabla ya exista, no hay que borrar nada
    public bool EsBarbero { get; set; }
}
