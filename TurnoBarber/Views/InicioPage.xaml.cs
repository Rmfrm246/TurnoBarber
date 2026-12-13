using TurnoBarber.ViewModels;

namespace TurnoBarber.Views;

public partial class InicioPage : ContentPage
{
    private readonly InicioViewModel elViewModel;

    public InicioPage(InicioViewModel viewModel)
    {
        InitializeComponent();
        elViewModel = viewModel;
        BindingContext = elViewModel;
    }

    // Cada vez que la pantalla sale, buscamos la próxima cita otra vez
    // Así si el usuario reservó o canceló, se ve el cambio de una vez
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await elViewModel.CargarCommand.ExecuteAsync(null);
    }
}
