namespace HelpDesk.Application.Comun.Excepciones;

public sealed class ExcepcionValidacionSolicitud : Exception
{
    public ExcepcionValidacionSolicitud(IReadOnlyDictionary<string, string[]> errors)
        : base("Se produjeron uno o más errores de validación.")
    {
        Errors = errors;
    }

    public IReadOnlyDictionary<string, string[]> Errors { get; }
}
