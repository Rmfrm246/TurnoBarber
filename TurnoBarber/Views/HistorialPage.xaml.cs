using TurnoBarber.ViewModels;

namespace TurnoBarber.Views;

public partial class HistorialPage : ContentPage
{
    private readonly HistorialViewModel elViewModel;

    public HistorialPage(HistorialViewModel viewModel)
    {
        InitializeComponent();
        elViewModel = viewModel;
        BindingContext = elViewModel;
    }

    // Cada vez que se entra a la pestaña se leen los cortes de SQLite
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await elViewModel.CargarCommand.ExecuteAsync(null);
    }
}
