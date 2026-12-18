using HelpDesk.Application.Abstracciones;
using HelpDesk.Domain.Entidades;
using HelpDesk.Infrastructure.Persistencia.Convertidores;
using Microsoft.EntityFrameworkCore;

namespace HelpDesk.Infrastructure.Persistencia;

public sealed class MesaAyudaDbContext : DbContext, IUnidadDeTrabajo
{
    public MesaAyudaDbContext(DbContextOptions<MesaAyudaDbContext> options)
        : base(options)
    {
    }

    public DbSet<Usuario> Usuarios => Set<Usuario>();

    public DbSet<Ticket> Tickets => Set<Ticket>();

    public DbSet<Comentario> Comentarios => Set<Comentario>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(MesaAyudaDbContext).Assembly);
    }

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder.Properties<DateTime>().HaveConversion<ConvertidorFechaUtc>();
    }
}
