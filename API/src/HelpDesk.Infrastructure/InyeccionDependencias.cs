using HelpDesk.Application.Abstracciones;
using HelpDesk.Infrastructure.Persistencia;
using HelpDesk.Infrastructure.Persistencia.Repositorios;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace HelpDesk.Infrastructure;

public static class InyeccionDependencias
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<OpcionesBaseDatos>(configuration.GetSection(OpcionesBaseDatos.SectionName));
        services.TryAddSingleton(TimeProvider.System);

        services.AddDbContext<MesaAyudaDbContext>((serviceProvider, options) =>
        {
            var connectionString = serviceProvider
                .GetRequiredService<IConfiguration>()
                .GetConnectionString(OpcionesBaseDatos.ConnectionStringName);

            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new InvalidOperationException(
                    $"La cadena de conexión '{OpcionesBaseDatos.ConnectionStringName}' no está configurada.");
            }

            options.UseSqlite(connectionString);
        });

        services.AddScoped<IUnidadDeTrabajo>(serviceProvider => serviceProvider.GetRequiredService<MesaAyudaDbContext>());
        services.AddScoped<IUsuarioRepositorio, UsuarioRepositorio>();
        services.AddScoped<ITicketRepositorio, TicketRepositorio>();
        services.AddScoped<IComentarioRepositorio, ComentarioRepositorio>();
        services.AddScoped<InicializadorBaseDatos>();

        return services;
    }
}
