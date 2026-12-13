using TurnoBarber.Views;

namespace TurnoBarber;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        // Registramos las pantallas que no están en las pestañas
        // pa poder ir a ellas con Shell.Current.GoToAsync(nameof(LaPagina))
        Routing.RegisterRoute(nameof(RegistroPage), typeof(RegistroPage));
        Routing.RegisterRoute(nameof(ReservarPage), typeof(ReservarPage));
    }
}
