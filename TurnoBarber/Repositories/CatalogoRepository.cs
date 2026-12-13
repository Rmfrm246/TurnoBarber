using TurnoBarber.Data;
using TurnoBarber.Models;

namespace TurnoBarber.Repositories;

// Este repositorio trae las listas fijas de la barbería: los barberos y los servicios
// Se usan pa llenar los Picker de las pantallas de reservar y de historial
public class CatalogoRepository
{
    private readonly BaseDatos laBd;

    public CatalogoRepository(BaseDatos baseDatos)
    {
        laBd = baseDatos;
    }

    public async Task<List<Barbero>> TraerBarberosAsync()
    {
        var conexion = await laBd.DameLaConexionAsync();
        return await conexion.Table<Barbero>().OrderBy(b => b.Nombre).ToListAsync();
    }

    public async Task<List<Servicio>> TraerServiciosAsync()
    {
        var conexion = await laBd.DameLaConexionAsync();
        return await conexion.Table<Servicio>().OrderBy(s => s.Precio).ToListAsync();
    }
}
