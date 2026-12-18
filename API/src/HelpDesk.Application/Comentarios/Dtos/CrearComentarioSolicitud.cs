using System.ComponentModel.DataAnnotations;
using HelpDesk.Application.Comun.Validacion;
using HelpDesk.Domain.Comun;

namespace HelpDesk.Application.Comentarios.Dtos;

public sealed record CrearComentarioSolicitud
{
    [Required(ErrorMessage = "El campo 'text' es obligatorio.")]
    [TextoSeguro(RestriccionesCampos.CommentTextMinLength, RestriccionesCampos.CommentTextMaxLength, AllowLineBreaks = true)]
    public string? Text { get; init; }
}
