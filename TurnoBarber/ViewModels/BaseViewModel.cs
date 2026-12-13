using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.Maui.ApplicationModel;

namespace TurnoBarber.ViewModels;

// Este es el ViewModel papá, todos los demás heredan de aquí
// Tiene lo que todos usan: saber si está ocupado y los mensajitos de alerta
public partial class BaseViewModel : ObservableObject
{
    // Cuando esto está en true se enseña la ruedita de cargando
    // El [ObservableProperty] crea solo la propiedad TaOcupao y avisa a la pantalla cuando cambia
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(NoTaOcupao))]
    private bool taOcupao;

    // Lo contrario de TaOcupao, sirve pa desactivar botones mientras se carga algo
    public bool NoTaOcupao => !TaOcupao;

    // Enseña un mensaje sencillo con un botón de OK
    protected static Task AvisarAsync(string titulo, string mensaje)
    {
        return Shell.Current.DisplayAlertAsync(titulo, mensaje, "OK");
    }

    // Pregunta algo y devuelve true si el usuario dijo que sí
    protected static Task<bool> PreguntarAsync(string titulo, string mensaje)
    {
        return Shell.Current.DisplayAlertAsync(titulo, mensaje, "Sí", "No");
    }

    // Convierte los errores técnicos en un mensaje que cualquiera entienda
    // Así el usuario no ve un chorro de cosas raras en inglés
    protected static string ExplicarElLio(Exception elError)
    {
        return elError switch
        {
            // Ojo con el orden: los errores más específicos van primero
            // porque FeatureNotEnabledException es hijo de InvalidOperationException
            FeatureNotEnabledException => "Esa función está apagada en el teléfono, préndela y vuelve a intentar",
            FeatureNotSupportedException => "Este teléfono no soporta esa función",
            PermissionException => "La app no tiene el permiso que necesita",
            HttpRequestException => "No se pudo conectar con el servidor, revisa el internet o la URL de la API",
            TaskCanceledException => "El servidor duró mucho en responder, intenta otra vez",
            InvalidOperationException => elError.Message,
            _ => $"Pasó algo inesperado: {elError.Message}"
        };
    }
}
