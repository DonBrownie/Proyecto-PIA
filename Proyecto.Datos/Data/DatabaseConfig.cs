using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Proyecto.Datos.Data;

namespace Proyecto.Datos.Data;

public static class DatabaseConfig
{
    public static IServiceCollection AddDatabase(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        string connectionString = configuration
            .GetConnectionString("MySql")
            ?? throw new InvalidOperationException(
                "No se encontró la conexión MySql.");
        string versionText = configuration[$"{PersistenceOptions.SectionName}:MySqlServerVersion"] ?? "8.0.36";
        if (!Version.TryParse(versionText, out Version? version))
        {
            throw new InvalidOperationException("La versión configurada de MySQL no es válida.");
        }

        services.AddDbContext<AppDbContext>(options =>
            options
                .UseMySql(connectionString, new MySqlServerVersion(version))
                .EnableDetailedErrors()
                .EnableSensitiveDataLogging()
        );

        return services;
    }
}