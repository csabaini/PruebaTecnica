using System.Text.Json;
using System.Text.Json.Serialization;
using HelpDesk.Api.Autenticacion;
using HelpDesk.Api.ManejoErrores;
using HelpDesk.Application.Abstracciones;
using HelpDesk.Infrastructure.Persistencia;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding.Metadata;
using Microsoft.OpenApi.Models;

namespace HelpDesk.Api.Extensiones;

public static class ExtensionesServicios
{
    public const string FrontendCorsPolicy = "Frontend";

    public static IServiceCollection AddApi(this IServiceCollection services, IConfiguration configuration)
    {
        services
            .AddControllers(options =>
            {
                options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
                options.ModelMetadataDetailsProviders.Add(new SystemTextJsonValidationMetadataProvider());
                ConfigureModelBindingMessages(options.ModelBindingMessageProvider);
            })
            .AddJsonOptions(options =>
            {
                options.AllowInputFormatterExceptionMessages = false;
                ConfigureJson(options.JsonSerializerOptions);
            });

        services.Configure<ApiBehaviorOptions>(options =>
            options.InvalidModelStateResponseFactory = FabricaRespuestaValidacion.Create);

        services.ConfigureHttpJsonOptions(options => ConfigureJson(options.SerializerOptions));

        services.AddProblemDetails(options =>
        {
            options.CustomizeProblemDetails = context =>
            {
                context.ProblemDetails.Instance ??= $"{context.HttpContext.Request.Method} {context.HttpContext.Request.Path}";
                context.ProblemDetails.Extensions["traceId"] = context.HttpContext.TraceIdentifier;
            };
        });
        services.AddExceptionHandler<ManejadorGlobalExcepciones>();

        services.AddHttpContextAccessor();
        services.AddScoped<IUsuarioActual, UsuarioActualHttp>();

        services
            .AddAuthentication(ConstantesAutenticacionHeader.SchemeName)
            .AddScheme<AuthenticationSchemeOptions, ManejadorAutenticacionHeader>(
                ConstantesAutenticacionHeader.SchemeName,
                _ => { });

        services.AddAuthorization(options =>
        {
            options.FallbackPolicy = new AuthorizationPolicyBuilder()
                .RequireAuthenticatedUser()
                .Build();
        });

        var allowedOrigins = configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
        services.AddCors(options =>
        {
            options.AddPolicy(FrontendCorsPolicy, policy => policy
                .WithOrigins(allowedOrigins)
                .WithHeaders("Content-Type", ConstantesAutenticacionHeader.HeaderName)
                .WithMethods("GET", "POST", "PUT", "PATCH"));
        });

        services.AddHealthChecks().AddDbContextCheck<MesaAyudaDbContext>();

        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(ConfigureSwagger);

        return services;
    }

    private static void ConfigureModelBindingMessages(DefaultModelBindingMessageProvider messages)
    {
        messages.SetMissingBindRequiredValueAccessor(field => $"No se envió un valor para el campo '{ToCamelCase(field)}'.");
        messages.SetMissingKeyOrValueAccessor(() => "Se requiere un valor.");
        messages.SetMissingRequestBodyRequiredValueAccessor(() => "El cuerpo de la solicitud es obligatorio.");
        messages.SetValueMustNotBeNullAccessor(value => $"El valor '{value}' no es válido.");
        messages.SetAttemptedValueIsInvalidAccessor((value, field) => $"El valor '{value}' no es válido para el campo '{ToCamelCase(field)}'.");
        messages.SetNonPropertyAttemptedValueIsInvalidAccessor(value => $"El valor '{value}' no es válido.");
        messages.SetUnknownValueIsInvalidAccessor(field => $"El valor enviado no es válido para el campo '{ToCamelCase(field)}'.");
        messages.SetNonPropertyUnknownValueIsInvalidAccessor(() => "El valor enviado no es válido.");
        messages.SetValueIsInvalidAccessor(value => $"El valor '{value}' no es válido.");
        messages.SetValueMustBeANumberAccessor(field => $"El campo '{ToCamelCase(field)}' debe ser un número.");
        messages.SetNonPropertyValueMustBeANumberAccessor(() => "El campo debe ser un número.");
    }

    private static string ToCamelCase(string value) =>
        string.IsNullOrEmpty(value) ? value : char.ToLowerInvariant(value[0]) + value[1..];

    private static void ConfigureJson(JsonSerializerOptions options)
    {
        options.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
        options.Converters.Add(new JsonStringEnumConverter(allowIntegerValues: false));
        options.UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow;
    }

    private static void ConfigureSwagger(Swashbuckle.AspNetCore.SwaggerGen.SwaggerGenOptions options)
    {
        options.SwaggerDoc("v1", new OpenApiInfo
        {
            Title = "API de Tickets de Soporte",
            Version = "v1",
            Description = "API REST para gestionar los tickets de soporte corporativo y sus comentarios. "
                + "Todos los endpoints requieren el encabezado X-User con el correo de quien hace la solicitud; si el usuario no existe se registra automáticamente. "
                + "Los errores siguen el estándar RFC 7807 (application/problem+json)."
        });

        options.EnableAnnotations();
        options.DescribeAllParametersInCamelCase();
        options.SupportNonNullableReferenceTypes();

        options.AddSecurityDefinition(ConstantesAutenticacionHeader.SchemeName, new OpenApiSecurityScheme
        {
            Name = ConstantesAutenticacionHeader.HeaderName,
            In = ParameterLocation.Header,
            Type = SecuritySchemeType.ApiKey,
            Description = "Identidad de quien hace la solicitud (correo electrónico), por ejemplo ana.perez@tecnova.com. "
                + "Es un reemplazo temporal que se cambiará por un token JWT."
        });

        options.AddSecurityRequirement(new OpenApiSecurityRequirement
        {
            [new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = ConstantesAutenticacionHeader.SchemeName
                }
            }] = []
        });
    }
}
