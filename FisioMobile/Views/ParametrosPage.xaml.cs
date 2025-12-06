namespace FisioMobile.Views;

using FisioMobile.ViewModels;

public partial class ParametrosPage : ContentPage
{
    private readonly ParametrosViewModel _viewModel;

    public ParametrosPage(ParametrosViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = _viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.LoadParametrosCommand.ExecuteAsync(null);
    }
}
