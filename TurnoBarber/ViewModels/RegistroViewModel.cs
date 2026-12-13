using System.Text.RegularExpressions;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TurnoBarber.Services;

namespace TurnoBarber.ViewModels;

// ViewModel de la pantalla de registro
// Aquí están las validaciones fuertes del formulario antes de crear la cuenta
public partial class RegistroViewModel : BaseViewModel
{
    private readonly AuthService elAuth;

    public RegistroViewModel(AuthService authService)
    {
        elAuth = authService;
    }

    [ObservableProperty]
    private string elNombre = string.Empty;

    [ObservableProperty]
    private string elCorreo = string.Empty;

    [ObservableProperty]
    private string elTelefono = string.Empty;

    [ObservableProperty]
    private string laClave = string.Empty;

    [ObservableProperty]
    private string repiteLaClave = string.Empty;

    [ObservableProperty]
    private string mensajeDeLio = string.Empty;

    [RelayCommand]
    private async Task CrearCuentaAsync()
    {
        MensajeDeLio = string.Empty;

        // Primero revisamos todo el formulario, si algo está mal nos paramos aquí
        string? queEstaMal = RevisarElFormulario();
        if (queEstaMal is not null)
        {
            MensajeDeLio = queEstaMal;
            return;
        }

        try
        {
            TaOcupao = true;

            var (salioBien, mensaje) = await elAuth.RegistrarAsync(ElNombre, ElCorreo, ElTelefono, LaClave);
            if (!salioBien)
            {
                MensajeDeLio = mensaje;
                return;
            }

            await AvisarAsync("Listo", mensaje);

            // Los dos puntitos quieren decir "volver pa atrás", o sea al login
            await Shell.Current.GoToAsync("..");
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

    // Revisa campo por campo y devuelve el primer error que encuentre
    // Si todo está bien devuelve null
    private string? RevisarElFormulario()
    {
        if (string.IsNullOrWhiteSpace(ElNombre) || ElNombre.Trim().Length < 3)
            return "Pon tu nombre, mínimo 3 letras";

        // Esta expresión regular revisa que el correo tenga algo@algo.algo
        if (string.IsNullOrWhiteSpace(ElCorreo) || !Regex.IsMatch(ElCorreo.Trim(), @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            return "Ese correo no es válido";

        // El teléfono es opcional pero si lo pone que tenga 10 números, como los de aquí 809 829 849
        string soloNumeros = new string(ElTelefono.Where(char.IsDigit).ToArray());
        if (!string.IsNullOrWhiteSpace(ElTelefono) && soloNumeros.Length != 10)
            return "El teléfono debe tener 10 números, ejemplo 8095551234";

        if (string.IsNullOrEmpty(LaClave) || LaClave.Length < 6)
            return "La contraseña debe tener mínimo 6 caracteres";

        if (LaClave != RepiteLaClave)
            return "Las contraseñas no son iguales";

        return null;
    }
}
