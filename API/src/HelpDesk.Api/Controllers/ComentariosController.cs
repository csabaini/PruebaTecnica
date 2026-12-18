using HelpDesk.Application.Comentarios;
using HelpDesk.Application.Comentarios.Dtos;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace HelpDesk.Api.Controllers;

[ApiController]
[Route("api/tickets/{ticketId:guid}/comments")]
[Produces("application/json")]
[SwaggerTag("Agregar y listar los comentarios de un ticket.")]
[SwaggerResponse(StatusCodes.Status401Unauthorized, "Falta el encabezado X-User o no es válido.", typeof(ProblemDetails))]
[SwaggerResponse(StatusCodes.Status404NotFound, "El ticket no existe.", typeof(ProblemDetails))]
[SwaggerResponse(StatusCodes.Status500InternalServerError, "Error inesperado del servidor. Use el traceId para encontrarlo en los logs.", typeof(ProblemDetails))]
public sealed class ComentariosController : ControllerBase
{
    private readonly IComentarioServicio _commentService;

    public ComentariosController(IComentarioServicio commentService)
    {
        _commentService = commentService;
    }

    [HttpGet]
    [SwaggerOperation(Summary = "Listar los comentarios de un ticket", Description = "Los comentarios se devuelven del más antiguo al más reciente.")]
    [SwaggerResponse(StatusCodes.Status200OK, "Solicitud exitosa.", typeof(IReadOnlyList<ComentarioRespuesta>))]
    public async Task<ActionResult<IReadOnlyList<ComentarioRespuesta>>> GetByTicket(
        Guid ticketId,
        CancellationToken cancellationToken)
    {
        var comments = await _commentService.GetByTicketIdAsync(ticketId, cancellationToken);
        return Ok(comments);
    }

    [HttpPost]
    [Consumes("application/json")]
    [SwaggerOperation(
        Summary = "Agregar un comentario a un ticket",
        Description = "El autor (createdBy) se toma del encabezado X-User. Los tickets cerrados no aceptan comentarios (409).")]
    [SwaggerResponse(StatusCodes.Status201Created, "Recurso creado.", typeof(ComentarioRespuesta))]
    [SwaggerResponse(StatusCodes.Status400BadRequest, "Datos no válidos. El objeto errors detalla cada campo con error.", typeof(ValidationProblemDetails))]
    [SwaggerResponse(StatusCodes.Status409Conflict, "Regla de negocio no cumplida: transición de estado no permitida o ticket cerrado.", typeof(ProblemDetails))]
    public async Task<ActionResult<ComentarioRespuesta>> Create(
        Guid ticketId,
        [FromBody] CrearComentarioSolicitud request,
        CancellationToken cancellationToken)
    {
        var comment = await _commentService.AddAsync(ticketId, request, cancellationToken);
        return Created($"/api/tickets/{ticketId}/comments/{comment.Id}", comment);
    }
}
