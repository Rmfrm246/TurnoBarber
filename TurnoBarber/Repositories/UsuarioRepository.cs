using TurnoBarber.Data;
using TurnoBarber.Models;

namespace TurnoBarber.Repositories;

// El repositorio de usuarios es el que habla directo con la tabla Usuarios
// La idea es que las pantallas no toquen la base de datos, sino que pasen por aquí
public class UsuarioRepository
{
    private readonly BaseDatos laBd;

    public UsuarioRepository(BaseDatos baseDatos)
    {
        laBd = baseDatos;
    }

    // Busca un usuario por el correo, si no lo encuentra devuelve null
    public async Task<Usuario?> BuscarPorCorreoAsync(string correo)
    {
        var conexion = await laBd.DameLaConexionAsync();
        return await conexion.Table<Usuario>()
                             .Where(u => u.Correo == correo)
                             .FirstOrDefaultAsync();
    }

    // Mete un usuario nuevo en la tabla
    public async Task<int> GuardarAsync(Usuario elUsuario)
    {
        var conexion = await laBd.DameLaConexionAsync();
        return await conexion.InsertAsync(elUsuario);
    }

    // Trae todos los clientes (o sea, los que no son barberos) pa el panel del barbero
    public async Task<List<Usuario>> TraerClientesAsync()
    {
        var conexion = await laBd.DameLaConexionAsync();
        return await conexion.Table<Usuario>()
                             .Where(u => u.EsBarbero == false)
                             .OrderBy(u => u.Nombre)
                             .ToListAsync();
    }

    // Borra un cliente y también todo su historial de cortes con sus fotos
    // Así no se quedan cortes huérfanos en la base de datos sin dueño
    public async Task BorrarClienteAsync(Usuario elCliente)
    {
        var conexion = await laBd.DameLaConexionAsync();

        var susCortes = await conexion.Table<HistorialCorte>()
                                      .Where(h => h.UsuarioId == elCliente.Id)
                                      .ToListAsync();
        foreach (var corte in susCortes)
        {
            try
            {
                if (corte.TieneFoto && File.Exists(corte.RutaFoto))
                    File.Delete(corte.RutaFoto);
            }
            catch
            {
                // Si una foto no se pudo borrar seguimos con las demás
            }
        }

        await conexion.ExecuteAsync("DELETE FROM HistorialCortes WHERE UsuarioId = ?", elCliente.Id);
        await conexion.DeleteAsync(elCliente);
    }
}
