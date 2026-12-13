using TurnoBarber.ViewModels;

namespace TurnoBarber.Views;

public partial class RegistroPage : ContentPage
{
    public RegistroPage(RegistroViewModel elViewModel)
    {
        InitializeComponent();
        BindingContext = elViewModel;
    }
}
