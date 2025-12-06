namespace FisioMobile;

using FisioMobile.Infrastructure;
using FisioMobile.Application;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Reflection;
using CommunityToolkit.Maui;
using FisioMobile.ViewModels;
using FisioMobile.Views;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();

        builder
            .UseMauiApp<App>()
            .UseMauiCommunityToolkit()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        var assembly = Assembly.GetExecutingAssembly();
        using var stream = assembly.GetManifestResourceStream("FisioMobile.appsettings.json");
        
        if (stream != null)
        {
            var config = new ConfigurationBuilder()
                .AddJsonStream(stream)
                .Build();
            
            builder.Configuration.AddConfiguration(config);
        }

        // Register Infrastructure and Application layers
        builder.Services.AddInfrastructure(builder.Configuration);
        builder.Services.AddApplication();

        // Register ViewModels
        builder.Services.AddTransient<ParametrosViewModel>();
        builder.Services.AddTransient<PacientesViewModel>();
        builder.Services.AddTransient<PacienteDetailViewModel>();
        builder.Services.AddTransient<DiagnosticosViewModel>();
        builder.Services.AddTransient<SesionesViewModel>();

        // Register Views
        builder.Services.AddTransient<ParametrosPage>();
        builder.Services.AddTransient<PacientesPage>();
        builder.Services.AddTransient<PacienteDetailPage>();
        builder.Services.AddTransient<DiagnosticosPage>();
        builder.Services.AddTransient<SesionesPage>();

#if DEBUG
        builder.Services.AddLogging(logging =>
        {
            logging.AddDebug();
        });
#endif

        return builder.Build();
    }
}
