using HelpDesk.Infrastructure.Persistencia;
using Serilog;

namespace HelpDesk.Api.Extensiones;

public static class ExtensionesAplicacion
{
    public static async Task InitializeDatabaseAsync(this WebApplication app)
    {
        await using var scope = app.Services.CreateAsyncScope();
        var initializer = scope.ServiceProvider.GetRequiredService<InicializadorBaseDatos>();
        await initializer.InitializeAsync();
    }

    public static WebApplication UseApiPipeline(this WebApplication app)
    {
        app.UseSerilogRequestLogging(options =>
        {
            options.MessageTemplate = "HTTP {RequestMethod} {RequestPath} respondió {StatusCode} en {Elapsed:0.0000} ms";
            options.EnrichDiagnosticContext = (diagnosticContext, httpContext) =>
            {
                diagnosticContext.Set("UserId", httpContext.User.Identity?.Name ?? "anonimo");
                diagnosticContext.Set("TraceId", httpContext.TraceIdentifier);
            };
        });

        app.UseExceptionHandler();
        app.UseStatusCodePages();

        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI(options =>
            {
                options.SwaggerEndpoint("/swagger/v1/swagger.json", "API de Tickets de Soporte v1");
                options.DocumentTitle = "API de Tickets de Soporte";
            });
        }
        else
        {
            app.UseHsts();
            app.UseHttpsRedirection();
        }

        app.UseCors(ExtensionesServicios.FrontendCorsPolicy);
        app.UseAuthentication();
        app.UseAuthorization();

        app.MapControllers();
        app.MapHealthChecks("/health").AllowAnonymous();

        return app;
    }
}
