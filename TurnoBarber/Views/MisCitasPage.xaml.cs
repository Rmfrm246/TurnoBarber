using TurnoBarber.ViewModels;

namespace TurnoBarber.Views;

public partial class MisCitasPage : ContentPage
{
    private readonly MisCitasViewModel elViewModel;

    public MisCitasPage(MisCitasViewModel viewModel)
    {
        InitializeComponent();
        elViewModel = viewModel;
        BindingContext = elViewModel;
    }

    // Cada vez que se entra a la pestaña se hace el GET pa tener la lista al día
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await elViewModel.CargarCommand.ExecuteAsync(null);
    }
}
