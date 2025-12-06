namespace FisioMobile.Infrastructure;

using FisioMobile.Core.Dtos.AppSettings;
using FisioMobile.Infrastructure.DataAccess;
using FisioMobile.Infrastructure.Interfaces.DataAccess;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        ConfigureAppSettings(services, configuration);

        var connectionString = configuration.GetConnectionString("DefaultConnection");
        
        if (string.IsNullOrEmpty(connectionString))
        {
            throw new InvalidOperationException(
                "La cadena de conexión 'DefaultConnection' no está configurada en appsettings.json");
        }

        services.AddDbContext<FisioDbContext>(options =>
        {
            options.UseSqlite(connectionString);
            
            #if DEBUG
            options.EnableSensitiveDataLogging();
            options.EnableDetailedErrors();
            #endif
        });

        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

        return services;
    }

    public static async Task InitializeDatabaseAsync(this IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<FisioDbContext>();
        await context.Database.EnsureCreatedAsync();
    }

    private static IServiceCollection ConfigureAppSettings(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<ParametroConfig>(
            configuration.GetSection(nameof(ParametroConfig)));

        return services;
    }
}
