using TurnoBarber.ViewModels;

namespace TurnoBarber.Views;

public partial class ReservarPage : ContentPage
{
    private readonly ReservarViewModel elViewModel;

    public ReservarPage(ReservarViewModel viewModel)
    {
        InitializeComponent();
        elViewModel = viewModel;
        BindingContext = elViewModel;
    }

    // Cuando la pantalla sale llenamos los Picker con los barberos y servicios
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await elViewModel.CargarCommand.ExecuteAsync(null);
    }
}
