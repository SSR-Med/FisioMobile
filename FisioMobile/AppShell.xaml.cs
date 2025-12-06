namespace FisioMobile
{
    using FisioMobile.Views;

    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            // Register routes for navigation
            Routing.RegisterRoute("pacientedetail", typeof(PacienteDetailPage));
            Routing.RegisterRoute("diagnosticos", typeof(DiagnosticosPage));
            Routing.RegisterRoute("sesiones", typeof(SesionesPage));
        }
    }
}
