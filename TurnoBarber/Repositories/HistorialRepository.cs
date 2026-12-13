using TurnoBarber.Data;
using TurnoBarber.Models;

namespace TurnoBarber.Repositories;

// Aquí está el CRUD completo del historial de cortes en SQLite
// Crear y editar van por GuardarAsync, leer por TraerLosCortesAsync y borrar por BorrarAsync
public class HistorialRepository
{
    private readonly BaseDatos laBd;

    public HistorialRepository(BaseDatos baseDatos)
    {
        laBd = baseDatos;
    }

    // LEER: trae todos los cortes de un usuario, del más nuevo al más viejo
    public async Task<List<HistorialCorte>> TraerLosCortesAsync(int usuarioId)
    {
        var conexion = await laBd.DameLaConexionAsync();

        var losCortes = await conexion.Table<HistorialCorte>()
                                      .Where(h => h.UsuarioId == usuarioId)
                                      .OrderByDescending(h => h.Fecha)
                                      .ToListAsync();

        // Aquí usamos la relación: con el BarberoId y el ServicioId buscamos los nombres
        // Lo hacemos con diccionarios pa que sea rápido y no hacer una consulta por cada corte
        var barberosPorId = (await conexion.Table<Barbero>().ToListAsync())
                            .ToDictionary(b => b.Id, b => b.Nombre);
        var serviciosPorId = (await conexion.Table<Servicio>().ToListAsync())
                             .ToDictionary(s => s.Id, s => s.Nombre);

        foreach (var corte in losCortes)
        {
            corte.NombreBarbero = barberosPorId.GetValueOrDefault(corte.BarberoId, "Sin barbero");
            corte.NombreServicio = serviciosPorId.GetValueOrDefault(corte.ServicioId, "Sin servicio");
        }

        return losCortes;
    }

    // CREAR o EDITAR: si el Id es 0 es nuevo y se inserta, si no se actualiza
    public async Task<int> GuardarAsync(HistorialCorte elCorte)
    {
        var conexion = await laBd.DameLaConexionAsync();

        if (elCorte.Id == 0)
            return await conexion.InsertAsync(elCorte);

        return await conexion.UpdateAsync(elCorte);
    }

    // BORRAR: elimina el corte y de paso borra la foto pa no dejar basura en el teléfono
    public async Task<int> BorrarAsync(HistorialCorte elCorte)
    {
        var conexion = await laBd.DameLaConexionAsync();
        int filasBorradas = await conexion.DeleteAsync(elCorte);

        try
        {
            if (elCorte.TieneFoto && File.Exists(elCorte.RutaFoto))
                File.Delete(elCorte.RutaFoto);
        }
        catch
        {
            // Si la foto no se pudo borrar no pasa nada, el registro ya se borró
        }

        return filasBorradas;
    }
}
