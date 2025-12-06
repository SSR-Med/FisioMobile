namespace FisioMobile.Views;

using FisioMobile.ViewModels;

public partial class PacienteDetailPage : ContentPage
{
    public PacienteDetailPage(PacienteDetailViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
