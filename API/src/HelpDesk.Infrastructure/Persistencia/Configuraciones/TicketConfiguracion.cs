using HelpDesk.Domain.Comun;
using HelpDesk.Domain.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HelpDesk.Infrastructure.Persistencia.Configuraciones;

public sealed class TicketConfiguracion : IEntityTypeConfiguration<Ticket>
{
    public void Configure(EntityTypeBuilder<Ticket> builder)
    {
        builder.ToTable("Tickets");

        builder.HasKey(ticket => ticket.Id);
        builder.Property(ticket => ticket.Id).ValueGeneratedNever();

        builder.Property(ticket => ticket.Title)
            .HasMaxLength(RestriccionesCampos.TitleMaxLength)
            .IsRequired();

        builder.Property(ticket => ticket.Description)
            .HasMaxLength(RestriccionesCampos.DescriptionMaxLength)
            .IsRequired();

        builder.Property(ticket => ticket.Priority).IsRequired();
        builder.Property(ticket => ticket.Status).IsRequired();
        builder.Property(ticket => ticket.CreatedAt).IsRequired();
        builder.Property(ticket => ticket.UpdatedAt).IsRequired();

        builder.Ignore(ticket => ticket.IsClosed);

        builder.HasOne(ticket => ticket.CreatedBy)
            .WithMany()
            .HasForeignKey(ticket => ticket.CreatedById)
            .HasConstraintName("FK_Tickets_Users_CreatedById")
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(ticket => new { ticket.Status, ticket.Priority, ticket.CreatedAt })
            .HasDatabaseName("IX_Tickets_Status_Priority_CreatedAt");
        builder.HasIndex(ticket => ticket.CreatedAt);
        builder.HasIndex(ticket => ticket.CreatedById);

        builder.HasMany<Comentario>()
            .WithOne()
            .HasForeignKey(comment => comment.TicketId)
            .HasConstraintName("FK_Comments_Tickets_TicketId")
            .OnDelete(DeleteBehavior.Cascade);
    }
}
