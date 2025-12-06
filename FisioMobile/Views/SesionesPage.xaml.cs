namespace FisioMobile.Views;

using FisioMobile.ViewModels;

public partial class SesionesPage : ContentPage
{
    public SesionesPage(SesionesViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
