using HelpDesk.Application.Comentarios;
using HelpDesk.Application.Tickets;
using HelpDesk.Application.Usuarios;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace HelpDesk.Application;

public static class InyeccionDependencias
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.TryAddSingleton(TimeProvider.System);
        services.AddScoped<IRegistroUsuarios, RegistroUsuarios>();
        services.AddScoped<ITicketServicio, TicketServicio>();
        services.AddScoped<IComentarioServicio, ComentarioServicio>();

        return services;
    }
}
