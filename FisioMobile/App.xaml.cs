namespace FisioMobile
{
    using FisioMobile.Infrastructure;
    using Microsoft.Maui;
    using Microsoft.Maui.Controls;

    public partial class App : Microsoft.Maui.Controls.Application
    {
        public App(IServiceProvider services)
        {
            InitializeComponent();
            
            // Inicializar base de datos
            InitializeDatabaseAsync(services).ConfigureAwait(false);
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }

        private static async Task InitializeDatabaseAsync(IServiceProvider services)
        {
            try
            {
                await services.InitializeDatabaseAsync();
            }
            catch (Exception ex)
            {
                // Log error - en producción deberías manejar esto apropiadamente
                System.Diagnostics.Debug.WriteLine($"Error inicializando base de datos: {ex.Message}");
            }
        }
    }
}
