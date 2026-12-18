using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace HelpDesk.Infrastructure.Persistencia.Convertidores;

public sealed class ConvertidorFechaUtc : ValueConverter<DateTime, DateTime>
{
    public ConvertidorFechaUtc()
        : base(
            value => value.Kind == DateTimeKind.Utc ? value : value.ToUniversalTime(),
            value => DateTime.SpecifyKind(value, DateTimeKind.Utc))
    {
    }
}
