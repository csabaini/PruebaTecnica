using HelpDesk.Domain.Entidades;
using HelpDesk.Domain.Enumeraciones;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace HelpDesk.Infrastructure.Persistencia;

public sealed class InicializadorBaseDatos
{
    private readonly MesaAyudaDbContext _dbContext;
    private readonly OpcionesBaseDatos _options;
    private readonly TimeProvider _timeProvider;
    private readonly ILogger<InicializadorBaseDatos> _logger;

    public InicializadorBaseDatos(
        MesaAyudaDbContext dbContext,
        IOptions<OpcionesBaseDatos> options,
        TimeProvider timeProvider,
        ILogger<InicializadorBaseDatos> logger)
    {
        _dbContext = dbContext;
        _options = options.Value;
        _timeProvider = timeProvider;
        _logger = logger;
    }

    public async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        if (_options.ApplyMigrationsOnStartup)
        {
            _logger.LogInformation("Aplicando las migraciones pendientes de la base de datos");
            await _dbContext.Database.MigrateAsync(cancellationToken);
        }

        if (_options.SeedSampleData && !await _dbContext.Tickets.AnyAsync(cancellationToken))
        {
            await SeedAsync(cancellationToken);
        }
    }

    private async Task SeedAsync(CancellationToken cancellationToken)
    {
        var now = _timeProvider.GetUtcNow().UtcDateTime;

        var ana = Usuario.Create("ana.perez@tecnova.com", "Ana Pérez", now.AddDays(-40));
        var luis = Usuario.Create("luis.gomez@tecnova.com", "Luis Gómez", now.AddDays(-40));
        var maria = Usuario.Create("maria.lopez@tecnova.com", "María López", now.AddDays(-40));
        var soporte = Usuario.Create("soporte@tecnova.com", "Mesa de Ayuda", now.AddDays(-40));

        var tickets = new List<Ticket>();

        Ticket Agregar(string title, string description, TicketPrioridad priority, Usuario author, DateTime createdAt, params TicketEstado[] path)
        {
            var ticket = Ticket.Create(title, description, priority, author, createdAt);
            var step = 1;
            foreach (var status in path)
            {
                ticket.ChangeStatus(status, createdAt.AddHours(step++));
            }

            tickets.Add(ticket);
            return ticket;
        }

        Agregar(
            "La conexión VPN se cae cada hora",
            "La VPN corporativa se desconecta aproximadamente cada sesenta minutos y obliga a iniciar sesión de nuevo.",
            TicketPrioridad.High,
            ana,
            now.AddHours(-5));

        Agregar(
            "Impresora del piso 3 atascada",
            "La impresora compartida junto a la sala de reuniones muestra un error de atasco de papel después de cada trabajo.",
            TicketPrioridad.Low,
            luis,
            now.AddHours(-4));

        var erpTicket = Agregar(
            "El módulo de facturas del ERP no funciona",
            "Los usuarios reciben un error HTTP 500 al abrir el módulo de facturas del ERP.",
            TicketPrioridad.Critical,
            maria,
            now.AddHours(-30),
            TicketEstado.InProgress);

        Agregar(
            "Restablecer contraseña de nuevo ingreso",
            "Una persona nueva en contabilidad necesita restablecer la contraseña inicial de su cuenta de dominio.",
            TicketPrioridad.Medium,
            ana,
            now.AddDays(-2),
            TicketEstado.InProgress,
            TicketEstado.Resolved);

        Agregar(
            "Monitor parpadea en recepción",
            "El monitor del equipo de recepción parpadea de forma intermitente y a veces se apaga por completo.",
            TicketPrioridad.Low,
            luis,
            now.AddDays(-12));

        Agregar(
            "Outlook no sincroniza el calendario",
            "Las reuniones creadas desde el celular no aparecen en el calendario de Outlook del equipo de escritorio.",
            TicketPrioridad.Medium,
            maria,
            now.AddDays(-9),
            TicketEstado.InProgress);

        Agregar(
            "Solicitud de licencia de Visio",
            "El área de procesos necesita una licencia de Visio para documentar los nuevos flujos de trabajo.",
            TicketPrioridad.Low,
            ana,
            now.AddDays(-20),
            TicketEstado.Closed);

        Agregar(
            "El sistema de nómina responde muy lento",
            "Al generar los recibos de nómina el sistema tarda más de cinco minutos en responder cada consulta.",
            TicketPrioridad.High,
            soporte,
            now.AddDays(-15),
            TicketEstado.InProgress);

        Agregar(
            "Correo con archivo sospechoso",
            "Varias personas recibieron un correo con un adjunto comprimido de un remitente desconocido.",
            TicketPrioridad.Critical,
            luis,
            now.AddDays(-1));

        Agregar(
            "Alta de usuario para practicante",
            "Se necesita crear la cuenta de dominio y el correo para el practicante que ingresa el lunes.",
            TicketPrioridad.Medium,
            maria,
            now.AddDays(-6),
            TicketEstado.InProgress,
            TicketEstado.Resolved,
            TicketEstado.Closed);

        Agregar(
            "No funciona el proyector de la sala B",
            "El proyector de la sala B no detecta la señal HDMI de ninguna laptop.",
            TicketPrioridad.Medium,
            soporte,
            now.AddDays(-3));

        Agregar(
            "Actualizar antivirus en equipos de ventas",
            "Los equipos del área de ventas muestran que la base de firmas del antivirus está desactualizada.",
            TicketPrioridad.High,
            ana,
            now.AddDays(-8));

        _dbContext.Usuarios.AddRange(ana, luis, maria, soporte);
        _dbContext.Tickets.AddRange(tickets);
        _dbContext.Comentarios.AddRange(
            Comentario.Create(
                erpTicket,
                "El equipo de infraestructura está revisando los logs del servidor de aplicaciones.",
                soporte,
                now.AddHours(-20)),
            Comentario.Create(
                erpTicket,
                "Se identificó un error de conexión con la base de datos de facturación.",
                luis,
                now.AddHours(-10)));

        await _dbContext.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Datos de ejemplo cargados en la base de datos");
    }
}
