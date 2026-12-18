namespace HelpDesk.Application.Comun.Excepciones;

public sealed class ExcepcionNoEncontrado : Exception
{
    public ExcepcionNoEncontrado(string resourceName, object key)
        : base($"No se encontró el {resourceName.ToLowerInvariant()} con id '{key}'.")
    {
        ResourceName = resourceName;
        Key = key;
    }

    public string ResourceName { get; }

    public object Key { get; }
}
