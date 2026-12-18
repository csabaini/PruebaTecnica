using System.ComponentModel.DataAnnotations;
using HelpDesk.Application.Comun.Validacion;
using HelpDesk.Domain.Enumeraciones;

namespace HelpDesk.Application.Tickets.Dtos;

public sealed record CambiarEstadoTicketSolicitud
{
    [Required(ErrorMessage = "El campo 'status' es obligatorio.")]
    [EnumDefinido]
    public TicketEstado? Status { get; init; }
}
