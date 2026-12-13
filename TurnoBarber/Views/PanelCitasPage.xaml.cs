using TurnoBarber.ViewModels;

namespace TurnoBarber.Views;

public partial class PanelCitasPage : ContentPage
{
    private readonly PanelCitasViewModel elViewModel;

    public PanelCitasPage(PanelCitasViewModel viewModel)
    {
        InitializeComponent();
        elViewModel = viewModel;
        BindingContext = elViewModel;
    }

    // Cada vez que el barbero entra a la pestaña se buscan las citas en la API
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await elViewModel.CargarCommand.ExecuteAsync(null);
    }
}
