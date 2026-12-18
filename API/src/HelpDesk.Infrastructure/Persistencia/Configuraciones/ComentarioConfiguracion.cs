using HelpDesk.Domain.Comun;
using HelpDesk.Domain.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HelpDesk.Infrastructure.Persistencia.Configuraciones;

public sealed class ComentarioConfiguracion : IEntityTypeConfiguration<Comentario>
{
    public void Configure(EntityTypeBuilder<Comentario> builder)
    {
        builder.ToTable("Comments");

        builder.HasKey(comment => comment.Id);
        builder.Property(comment => comment.Id).ValueGeneratedNever();

        builder.Property(comment => comment.Text)
            .HasMaxLength(RestriccionesCampos.CommentTextMaxLength)
            .IsRequired();

        builder.Property(comment => comment.CreatedAt).IsRequired();

        builder.HasOne(comment => comment.CreatedBy)
            .WithMany()
            .HasForeignKey(comment => comment.CreatedById)
            .HasConstraintName("FK_Comments_Users_CreatedById")
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(comment => new { comment.TicketId, comment.CreatedAt });
        builder.HasIndex(comment => comment.CreatedById);
    }
}
