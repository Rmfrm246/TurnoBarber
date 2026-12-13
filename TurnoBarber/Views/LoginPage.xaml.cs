using TurnoBarber.ViewModels;

namespace TurnoBarber.Views;

public partial class LoginPage : ContentPage
{
    // El ViewModel llega solo por inyección de dependencias (lo registramos en MauiProgram)
    public LoginPage(LoginViewModel elViewModel)
    {
        InitializeComponent();
        BindingContext = elViewModel;
    }
}
