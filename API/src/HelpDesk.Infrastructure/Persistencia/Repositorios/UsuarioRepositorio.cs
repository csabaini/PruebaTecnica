using HelpDesk.Application.Abstracciones;
using HelpDesk.Domain.Entidades;
using Microsoft.EntityFrameworkCore;

namespace HelpDesk.Infrastructure.Persistencia.Repositorios;

public sealed class UsuarioRepositorio : IUsuarioRepositorio
{
    private readonly MesaAyudaDbContext _dbContext;

    public UsuarioRepositorio(MesaAyudaDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<Usuario?> GetByEmailAsync(string email, CancellationToken cancellationToken) =>
        _dbContext.Usuarios.FirstOrDefaultAsync(user => user.Email == email, cancellationToken);

    public void Add(Usuario user) => _dbContext.Usuarios.Add(user);
}
