using TurnoBarber.ViewModels;

namespace TurnoBarber.Views;

public partial class ClientesPage : ContentPage
{
    private readonly ClientesViewModel elViewModel;

    public ClientesPage(ClientesViewModel viewModel)
    {
        InitializeComponent();
        elViewModel = viewModel;
        BindingContext = elViewModel;
    }

    // Cada vez que se entra a la pestaña se vuelve a leer la lista de clientes
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await elViewModel.CargarCommand.ExecuteAsync(null);
    }
}
