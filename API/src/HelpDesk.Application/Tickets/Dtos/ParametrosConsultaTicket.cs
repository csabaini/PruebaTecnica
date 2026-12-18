using System.ComponentModel.DataAnnotations;
using HelpDesk.Application.Comun.Validacion;
using HelpDesk.Domain.Enumeraciones;

namespace HelpDesk.Application.Tickets.Dtos;

public sealed class ParametrosConsultaTicket
{
    public const int DefaultPage = 1;
    public const int DefaultPageSize = 10;
    public const int MaxPageSize = 100;
    public const int MaxSearchTextLength = 100;

    [EnumDefinido]
    public TicketEstado? Status { get; init; }

    [EnumDefinido]
    public TicketPrioridad? Priority { get; init; }

    [TextoSeguro(0, MaxSearchTextLength)]
    public string? Q { get; init; }

    [Range(1, int.MaxValue, ErrorMessage = "El parámetro 'page' debe ser mayor o igual a 1.")]
    public int? Page { get; init; }

    [Range(1, MaxPageSize, ErrorMessage = "El parámetro 'pageSize' debe estar entre 1 y 100.")]
    public int? PageSize { get; init; }

    [EnumDefinido]
    public CampoOrdenTicket? SortBy { get; init; }

    [EnumDefinido]
    public DireccionOrden? SortDirection { get; init; }
}
