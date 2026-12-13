namespace TurnoBarber;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();

        // Forzamos el tema claro pa que los colores se vean igualitos en todos los teléfonos
        // Si no, en los celulares con modo oscuro las letras se ponen blancas y no se ven
        UserAppTheme = AppTheme.Light;
    }

    // Aquí arranca la ventana con el AppShell, que es el que maneja la navegación
    protected override Window CreateWindow(IActivationState? activationState)
    {
        return new Window(new AppShell());
    }
}
