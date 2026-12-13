using SQLite;
using TurnoBarber.Models;
using TurnoBarber.Services;

namespace TurnoBarber.Data;

// Esta clase es la que maneja la conexión con SQLite
// La primera vez que se usa crea las tablas y mete los barberos y servicios de prueba
// Se registra como Singleton en MauiProgram pa que toda la app use la misma conexión
public class BaseDatos
{
    // Así se va a llamar el archivo de la base de datos dentro del teléfono
    private const string ElArchivo = "turnobarber.db3";

    // Aquí guardamos la conexión una vez que se abre pa no estar abriéndola a cada rato
    private SQLiteAsyncConnection? laConexion;

    // Este candado es pa que si dos pantallas piden la conexión al mismo tiempo
    // no se creen las tablas dos veces y se arme un lío
    private readonly SemaphoreSlim elCandado = new(1, 1);

    // La ruta completa del archivo, FileSystem.AppDataDirectory es la carpeta privada de la app
    public static string DondeEstaLaBd => Path.Combine(FileSystem.AppDataDirectory, ElArchivo);

    // Este método devuelve la conexión lista pa usar con SQLiteAsyncConnection
    public async Task<SQLiteAsyncConnection> DameLaConexionAsync()
    {
        // Si ya estaba abierta la devolvemos de una vez
        if (laConexion is not null)
            return laConexion;

        await elCandado.WaitAsync();
        try
        {
            if (laConexion is null)
            {
                var conexionNueva = new SQLiteAsyncConnection(
                    DondeEstaLaBd,
                    SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.Create | SQLiteOpenFlags.SharedCache);

                // Creamos las tablas, si ya existen SQLite no hace nada, tranquilo
                await conexionNueva.CreateTableAsync<Usuario>();
                await conexionNueva.CreateTableAsync<Barbero>();
                await conexionNueva.CreateTableAsync<Servicio>();
                await conexionNueva.CreateTableAsync<HistorialCorte>();

                await LlenarConDatosDePruebaAsync(conexionNueva);

                laConexion = conexionNueva;
            }

            return laConexion;
        }
        finally
        {
            // Soltamos el candado siempre, aunque haya pasado un error
            elCandado.Release();
        }
    }

    // Si las tablas de barberos y servicios están vacías les metemos unos datos de ejemplo
    // Así la app no arranca pelá y se puede probar de una vez
    private static async Task LlenarConDatosDePruebaAsync(SQLiteAsyncConnection conexion)
    {
        int cuantosBarberos = await conexion.Table<Barbero>().CountAsync();
        if (cuantosBarberos == 0)
        {
            await conexion.InsertAllAsync(new List<Barbero>
            {
                new() { Nombre = "Junior El Maestro" },
                new() { Nombre = "Papo" },
                new() { Nombre = "El Menor" }
            });
        }

        // Creamos la cuenta del barbero (el administrador) si todavía no existe
        // Con esta cuenta se entra al panel pa ver todas las citas y los clientes
        const string CorreoDelBarbero = "admin@turnobarber.com";
        var elAdmin = await conexion.Table<Usuario>()
                                    .Where(u => u.Correo == CorreoDelBarbero)
                                    .FirstOrDefaultAsync();
        if (elAdmin is null)
        {
            await conexion.InsertAsync(new Usuario
            {
                Nombre = "Barbería TurnoBarber",
                Correo = CorreoDelBarbero,
                Telefono = string.Empty,
                ContrasenaHash = Seguridad.HashearLaClave("barbero123"),
                EsBarbero = true
            });
        }

        int cuantosServicios = await conexion.Table<Servicio>().CountAsync();
        if (cuantosServicios == 0)
        {
            await conexion.InsertAllAsync(new List<Servicio>
            {
                new() { Nombre = "Corte clásico", Precio = 300 },
                new() { Nombre = "Corte + barba", Precio = 450 },
                new() { Nombre = "Barba nada más", Precio = 200 },
                new() { Nombre = "Cerquillo", Precio = 100 },
                new() { Nombre = "Corte de chamaco", Precio = 250 }
            });
        }
    }
}
