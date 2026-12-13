using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TurnoBarber.Services;
using TurnoBarber.Views;

namespace TurnoBarber.ViewModels;

// ViewModel de la pantalla de login
// Aquí se valida el formulario y se le pregunta al AuthService si la clave cuadra
public partial class LoginViewModel : BaseViewModel
{
    private readonly AuthService elAuth;

    public LoginViewModel(AuthService authService)
    {
        elAuth = authService;
    }

    [ObservableProperty]
    private string elCorreo = string.Empty;

    [ObservableProperty]
    private string laClave = string.Empty;

    // Aquí se pone el mensaje rojo cuando algo está mal en el formulario
    [ObservableProperty]
    private string mensajeDeLio = string.Empty;

    // El [RelayCommand] crea solo el EntrarCommand que se usa en el botón
    [RelayCommand]
    private async Task EntrarAsync()
    {
        MensajeDeLio = string.Empty;

        // Validación: que no deje nada vacío
        if (string.IsNullOrWhiteSpace(ElCorreo) || string.IsNullOrWhiteSpace(LaClave))
        {
            MensajeDeLio = "Escribe tu correo y tu contraseña";
            return;
        }

        try
        {
            TaOcupao = true;

            bool cuadro = await elAuth.EntrarAsync(ElCorreo, LaClave);
            if (!cuadro)
            {
                MensajeDeLio = "El correo o la contraseña están mal";
                return;
            }

            // Limpiamos la clave por seguridad
            LaClave = string.Empty;

            // Si el que entró es el barbero lo mandamos pa su panel
            // si es un cliente normal se va pa la pantalla de inicio
            if (elAuth.QuienEstaDentro?.EsBarbero == true)
                await Shell.Current.GoToAsync("//panelcitas");
            else
                await Shell.Current.GoToAsync("//inicio");
        }
        catch (Exception ex)
        {
            await AvisarAsync("Error", ExplicarElLio(ex));
        }
        finally
        {
            TaOcupao = false;
        }
    }

    [RelayCommand]
    private Task IrARegistrarmeAsync()
    {
        return Shell.Current.GoToAsync(nameof(RegistroPage));
    }
}
