namespace HelpDesk.Domain.Excepciones;

public abstract class ExcepcionDominio : Exception
{
    protected ExcepcionDominio(string message)
        : base(message)
    {
    }
}
