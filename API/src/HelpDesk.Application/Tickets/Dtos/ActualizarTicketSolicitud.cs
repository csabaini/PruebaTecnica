using System.ComponentModel.DataAnnotations;
using HelpDesk.Application.Comun.Validacion;
using HelpDesk.Domain.Comun;
using HelpDesk.Domain.Enumeraciones;

namespace HelpDesk.Application.Tickets.Dtos;

public sealed record ActualizarTicketSolicitud
{
    [Required(ErrorMessage = "El campo 'title' es obligatorio.")]
    [TextoSeguro(RestriccionesCampos.TitleMinLength, RestriccionesCampos.TitleMaxLength)]
    public string? Title { get; init; }

    [Required(ErrorMessage = "El campo 'description' es obligatorio.")]
    [TextoSeguro(RestriccionesCampos.DescriptionMinLength, RestriccionesCampos.DescriptionMaxLength, AllowLineBreaks = true)]
    public string? Description { get; init; }

    [Required(ErrorMessage = "El campo 'priority' es obligatorio.")]
    [EnumDefinido]
    public TicketPrioridad? Priority { get; init; }
}
