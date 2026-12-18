namespace HelpDesk.Domain.Excepciones;

public sealed class ExcepcionValidacionDominio : ExcepcionDominio
{
    public ExcepcionValidacionDominio(string fieldName, string message)
        : base(message)
    {
        FieldName = fieldName;
    }

    public string FieldName { get; }
}
