namespace FisioMobile.Views;

using FisioMobile.ViewModels;

public partial class PacientesPage : ContentPage
{
    private readonly PacientesViewModel _viewModel;

    public PacientesPage(PacientesViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = _viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.LoadPacientesCommand.ExecuteAsync(null);
    }
}
