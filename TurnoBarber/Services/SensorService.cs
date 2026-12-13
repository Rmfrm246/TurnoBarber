using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Devices.Sensors;
using Microsoft.Maui.Media;

namespace TurnoBarber.Services;

// Este servicio es el que se encarga del hardware del teléfono
// Aquí usamos la cámara pa tirar fotos y el GPS pa saber dónde está uno
public class SensorService
{
    // Abre la cámara, tira la foto y la copia a la carpeta de la app
    // Devuelve la ruta de la foto o null si el usuario se arrepintió y no la tiró
    public async Task<string?> TirarFotoAsync()
    {
        if (!MediaPicker.Default.IsCaptureSupported)
            throw new InvalidOperationException("Este teléfono no tiene cámara disponible");

        // Pedimos permiso de la cámara, si dice que no, no hay nada que hacer
        var permisoCamara = await Permissions.RequestAsync<Permissions.Camera>();
        if (permisoCamara != PermissionStatus.Granted)
            throw new InvalidOperationException("Tienes que darle permiso a la cámara pa tirar la foto");

        FileResult? laFoto = await MediaPicker.Default.CapturePhotoAsync();
        if (laFoto is null)
            return null;

        // Le ponemos un nombre con la fecha y la hora pa que nunca se repita
        string rutaNueva = Path.Combine(FileSystem.AppDataDirectory, $"corte_{DateTime.Now:yyyyMMdd_HHmmss}.jpg");

        // Copiamos la foto a la carpeta de la app pa que no se pierda
        await using Stream loQueViene = await laFoto.OpenReadAsync();
        await using FileStream dondeVa = File.OpenWrite(rutaNueva);
        await loQueViene.CopyToAsync(dondeVa);

        return rutaNueva;
    }

    // Usa el GPS pa saber dónde está el teléfono ahora mismo
    public async Task<Location> DondeEstoyAsync()
    {
        var permisoUbicacion = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();
        if (permisoUbicacion != PermissionStatus.Granted)
            throw new InvalidOperationException("Tienes que darle permiso a la ubicación pa calcular la distancia");

        // Precisión media y máximo 10 segundos esperando, pa que no se quede pegao
        var lapeticion = new GeolocationRequest(GeolocationAccuracy.Medium, TimeSpan.FromSeconds(10));
        Location? dondeEstoy = await Geolocation.Default.GetLocationAsync(lapeticion);

        return dondeEstoy ?? throw new InvalidOperationException("No se pudo sacar la ubicación, prende el GPS y vuelve a intentar");
    }

    // Calcula cuántos kilómetros hay entre dos puntos
    public static double CuantosKmHay(Location desde, Location hasta)
    {
        return Location.CalculateDistance(desde, hasta, DistanceUnits.Kilometers);
    }
}
