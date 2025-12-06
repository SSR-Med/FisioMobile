namespace FisioMobile.Views;

using FisioMobile.ViewModels;

public partial class DiagnosticosPage : ContentPage
{
    public DiagnosticosPage(DiagnosticosViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
