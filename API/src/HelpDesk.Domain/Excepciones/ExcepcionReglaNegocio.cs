namespace HelpDesk.Domain.Excepciones;

public abstract class ExcepcionReglaNegocio : ExcepcionDominio
{
    protected ExcepcionReglaNegocio(string message)
        : base(message)
    {
    }
}
