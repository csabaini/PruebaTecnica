namespace HelpDesk.Application.Abstracciones;

public interface IUnidadDeTrabajo
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
