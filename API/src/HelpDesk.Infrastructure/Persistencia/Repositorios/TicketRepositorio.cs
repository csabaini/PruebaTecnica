using HelpDesk.Application.Abstracciones;
using HelpDesk.Application.Comun.Modelos;
using HelpDesk.Application.Tickets;
using HelpDesk.Domain.Entidades;
using Microsoft.EntityFrameworkCore;

namespace HelpDesk.Infrastructure.Persistencia.Repositorios;

public sealed class TicketRepositorio : ITicketRepositorio
{
    private const char LikeEscapeCharacter = '\\';

    private readonly MesaAyudaDbContext _dbContext;

    public TicketRepositorio(MesaAyudaDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<Ticket?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
        _dbContext.Tickets
            .Include(ticket => ticket.CreatedBy)
            .FirstOrDefaultAsync(ticket => ticket.Id == id, cancellationToken);

    public Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken) =>
        _dbContext.Tickets.AnyAsync(ticket => ticket.Id == id, cancellationToken);

    public async Task<ResultadoPaginado<Ticket>> SearchAsync(
        CriteriosBusquedaTicket criteria,
        CancellationToken cancellationToken)
    {
        var query = _dbContext.Tickets
            .AsNoTracking()
            .Include(ticket => ticket.CreatedBy)
            .AsQueryable();

        if (criteria.Status.HasValue)
        {
            query = query.Where(ticket => ticket.Status == criteria.Status.Value);
        }

        if (criteria.Priority.HasValue)
        {
            query = query.Where(ticket => ticket.Priority == criteria.Priority.Value);
        }

        if (!string.IsNullOrWhiteSpace(criteria.SearchText))
        {
            var pattern = $"%{EscapeLikePattern(criteria.SearchText)}%";

            query = query.Where(ticket =>
                EF.Functions.Like(ticket.Title, pattern, LikeEscapeCharacter.ToString()) ||
                EF.Functions.Like(ticket.Description, pattern, LikeEscapeCharacter.ToString()));
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await ApplySorting(query, criteria.SortBy, criteria.SortDirection)
            .Skip((criteria.Page - 1) * criteria.PageSize)
            .Take(criteria.PageSize)
            .ToListAsync(cancellationToken);

        return new ResultadoPaginado<Ticket>(items, criteria.Page, criteria.PageSize, totalCount);
    }

    public void Add(Ticket ticket) => _dbContext.Tickets.Add(ticket);

    private static IQueryable<Ticket> ApplySorting(
        IQueryable<Ticket> query,
        CampoOrdenTicket sortBy,
        DireccionOrden direction)
    {
        var descending = direction == DireccionOrden.Desc;

        var ordered = sortBy switch
        {
            CampoOrdenTicket.UpdatedAt => descending
                ? query.OrderByDescending(ticket => ticket.UpdatedAt)
                : query.OrderBy(ticket => ticket.UpdatedAt),
            CampoOrdenTicket.Priority => descending
                ? query.OrderByDescending(ticket => ticket.Priority)
                : query.OrderBy(ticket => ticket.Priority),
            CampoOrdenTicket.Status => descending
                ? query.OrderByDescending(ticket => ticket.Status)
                : query.OrderBy(ticket => ticket.Status),
            CampoOrdenTicket.Title => descending
                ? query.OrderByDescending(ticket => ticket.Title)
                : query.OrderBy(ticket => ticket.Title),
            _ => descending
                ? query.OrderByDescending(ticket => ticket.CreatedAt)
                : query.OrderBy(ticket => ticket.CreatedAt)
        };

        return ordered.ThenBy(ticket => ticket.Id);
    }

    private static string EscapeLikePattern(string value) =>
        value
            .Replace(LikeEscapeCharacter.ToString(), $"{LikeEscapeCharacter}{LikeEscapeCharacter}")
            .Replace("%", $"{LikeEscapeCharacter}%")
            .Replace("_", $"{LikeEscapeCharacter}_");
}
