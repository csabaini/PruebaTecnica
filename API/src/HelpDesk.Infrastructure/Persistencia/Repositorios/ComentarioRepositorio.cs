using HelpDesk.Application.Abstracciones;
using HelpDesk.Domain.Entidades;
using Microsoft.EntityFrameworkCore;

namespace HelpDesk.Infrastructure.Persistencia.Repositorios;

public sealed class ComentarioRepositorio : IComentarioRepositorio
{
    private readonly MesaAyudaDbContext _dbContext;

    public ComentarioRepositorio(MesaAyudaDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<Comentario>> GetByTicketIdAsync(Guid ticketId, CancellationToken cancellationToken) =>
        await _dbContext.Comentarios
            .AsNoTracking()
            .Include(comment => comment.CreatedBy)
            .Where(comment => comment.TicketId == ticketId)
            .OrderBy(comment => comment.CreatedAt)
            .ThenBy(comment => comment.Id)
            .ToListAsync(cancellationToken);

    public void Add(Comentario comment) => _dbContext.Comentarios.Add(comment);
}
