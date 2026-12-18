using HelpDesk.Application.Comun.Modelos;
using HelpDesk.Application.Tickets;
using HelpDesk.Application.Tickets.Dtos;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace HelpDesk.Api.Controllers;

[ApiController]
[Route("api/tickets")]
[Produces("application/json")]
[SwaggerTag("Crear, buscar, actualizar y cambiar el estado de los tickets de soporte.")]
[SwaggerResponse(StatusCodes.Status401Unauthorized, "Falta el encabezado X-User o no es válido.", typeof(ProblemDetails))]
[SwaggerResponse(StatusCodes.Status500InternalServerError, "Error inesperado del servidor. Use el traceId para encontrarlo en los logs.", typeof(ProblemDetails))]
public sealed class TicketsController : ControllerBase
{
    private readonly ITicketServicio _ticketService;

    public TicketsController(ITicketServicio ticketService)
    {
        _ticketService = ticketService;
    }

    [HttpGet]
    [SwaggerOperation(
        Summary = "Buscar tickets",
        Description = "Devuelve una página de tickets. Filtros: status, priority y q (texto contenido en el título o la descripción). "
            + "Paginación: page (por defecto 1) y pageSize (por defecto 10, máximo 100). "
            + "Orden: sortBy (CreatedAt, UpdatedAt, Priority, Status, Title) y sortDirection (Asc, Desc; por defecto CreatedAt Desc).")]
    [SwaggerResponse(StatusCodes.Status200OK, "Solicitud exitosa.", typeof(ResultadoPaginado<TicketRespuesta>))]
    [SwaggerResponse(StatusCodes.Status400BadRequest, "Datos no válidos. El objeto errors detalla cada campo con error.", typeof(ValidationProblemDetails))]
    public async Task<ActionResult<ResultadoPaginado<TicketRespuesta>>> Search(
        [FromQuery] ParametrosConsultaTicket query,
        CancellationToken cancellationToken)
    {
        var result = await _ticketService.SearchAsync(query, cancellationToken);
        return Ok(result);
    }

    [HttpGet("{id:guid}", Name = nameof(GetById))]
    [SwaggerOperation(Summary = "Obtener un ticket por id")]
    [SwaggerResponse(StatusCodes.Status200OK, "Solicitud exitosa.", typeof(TicketRespuesta))]
    [SwaggerResponse(StatusCodes.Status404NotFound, "El ticket no existe.", typeof(ProblemDetails))]
    public async Task<ActionResult<TicketRespuesta>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var ticket = await _ticketService.GetByIdAsync(id, cancellationToken);
        return Ok(ticket);
    }

    [HttpPost]
    [Consumes("application/json")]
    [SwaggerOperation(
        Summary = "Crear un ticket",
        Description = "Crea un ticket en estado Open. El autor (createdBy) se toma del encabezado X-User, nunca del cuerpo.")]
    [SwaggerResponse(StatusCodes.Status201Created, "Recurso creado.", typeof(TicketRespuesta))]
    [SwaggerResponse(StatusCodes.Status400BadRequest, "Datos no válidos. El objeto errors detalla cada campo con error.", typeof(ValidationProblemDetails))]
    public async Task<ActionResult<TicketRespuesta>> Create(
        [FromBody] CrearTicketSolicitud request,
        CancellationToken cancellationToken)
    {
        var ticket = await _ticketService.CreateAsync(request, cancellationToken);
        return CreatedAtRoute(nameof(GetById), new { id = ticket.Id }, ticket);
    }

    [HttpPut("{id:guid}")]
    [Consumes("application/json")]
    [SwaggerOperation(
        Summary = "Actualizar los datos principales de un ticket",
        Description = "Reemplaza el título, la descripción y la prioridad. El estado se cambia con PATCH /api/tickets/{id}/status. Un ticket cerrado no se puede modificar (409).")]
    [SwaggerResponse(StatusCodes.Status200OK, "Solicitud exitosa.", typeof(TicketRespuesta))]
    [SwaggerResponse(StatusCodes.Status400BadRequest, "Datos no válidos. El objeto errors detalla cada campo con error.", typeof(ValidationProblemDetails))]
    [SwaggerResponse(StatusCodes.Status404NotFound, "El ticket no existe.", typeof(ProblemDetails))]
    [SwaggerResponse(StatusCodes.Status409Conflict, "Regla de negocio no cumplida: transición de estado no permitida o ticket cerrado.", typeof(ProblemDetails))]
    public async Task<ActionResult<TicketRespuesta>> Update(
        Guid id,
        [FromBody] ActualizarTicketSolicitud request,
        CancellationToken cancellationToken)
    {
        var ticket = await _ticketService.UpdateAsync(id, request, cancellationToken);
        return Ok(ticket);
    }

    [HttpPatch("{id:guid}/status")]
    [Consumes("application/json")]
    [SwaggerOperation(
        Summary = "Cambiar el estado de un ticket",
        Description = "Transiciones permitidas: Open -> InProgress | Closed; InProgress -> Open | Resolved; Resolved -> InProgress | Closed; Closed es final. "
            + "Cualquier otra transición devuelve 409. La respuesta indica los siguientes estados permitidos en allowedStatusTransitions.")]
    [SwaggerResponse(StatusCodes.Status200OK, "Solicitud exitosa.", typeof(TicketRespuesta))]
    [SwaggerResponse(StatusCodes.Status400BadRequest, "Datos no válidos. El objeto errors detalla cada campo con error.", typeof(ValidationProblemDetails))]
    [SwaggerResponse(StatusCodes.Status404NotFound, "El ticket no existe.", typeof(ProblemDetails))]
    [SwaggerResponse(StatusCodes.Status409Conflict, "Regla de negocio no cumplida: transición de estado no permitida o ticket cerrado.", typeof(ProblemDetails))]
    public async Task<ActionResult<TicketRespuesta>> ChangeStatus(
        Guid id,
        [FromBody] CambiarEstadoTicketSolicitud request,
        CancellationToken cancellationToken)
    {
        var ticket = await _ticketService.ChangeStatusAsync(id, request, cancellationToken);
        return Ok(ticket);
    }
}
