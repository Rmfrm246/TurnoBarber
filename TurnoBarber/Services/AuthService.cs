using TurnoBarber.Models;
using TurnoBarber.Repositories;

namespace TurnoBarber.Services;

// Este servicio maneja todo lo del login: registrarse, entrar y salirse
// Es Singleton, entonces el usuario que entró se queda guardado mientras la app esté abierta
public class AuthService
{
    private readonly UsuarioRepository repoUsuarios;

    public AuthService(UsuarioRepository usuarioRepository)
    {
        repoUsuarios = usuarioRepository;
    }

    // Aquí se guarda quién está dentro de la app ahora mismo
    // Si es null es porque nadie ha iniciado sesión
    public Usuario? QuienEstaDentro { get; private set; }

    // Registra un usuario nuevo, devuelve si se pudo y un mensajito explicando
    public async Task<(bool salioBien, string mensaje)> RegistrarAsync(string nombre, string correo, string telefono, string clave)
    {
        // Ponemos el correo en minúscula y sin espacios pa que no haya duplicados raros
        string correoLimpio = correo.Trim().ToLowerInvariant();

        var yaExiste = await repoUsuarios.BuscarPorCorreoAsync(correoLimpio);
        if (yaExiste is not null)
            return (false, "Ya hay una cuenta con ese correo, prueba con otro");

        var usuarioNuevo = new Usuario
        {
            Nombre = nombre.Trim(),
            Correo = correoLimpio,
            Telefono = telefono.Trim(),
            ContrasenaHash = Seguridad.HashearLaClave(clave)
        };

        await repoUsuarios.GuardarAsync(usuarioNuevo);
        return (true, "Cuenta creada, ya puedes entrar");
    }

    // Revisa si el correo y la clave cuadran con lo que está guardado
    public async Task<bool> EntrarAsync(string correo, string clave)
    {
        string correoLimpio = correo.Trim().ToLowerInvariant();
        var elUsuario = await repoUsuarios.BuscarPorCorreoAsync(correoLimpio);

        // Comparamos el hash de lo que escribió con el hash guardado, nunca la clave en texto
        if (elUsuario is null || elUsuario.ContrasenaHash != Seguridad.HashearLaClave(clave))
            return false;

        QuienEstaDentro = elUsuario;
        return true;
    }

    // Cerrar sesión es tan fácil como olvidar quién estaba dentro
    public void Salirse()
    {
        QuienEstaDentro = null;
    }
}
