namespace HelpDesk.Infrastructure.Persistencia;

public sealed class OpcionesBaseDatos
{
    public const string SectionName = "Database";

    public const string ConnectionStringName = "HelpDesk";

    public bool ApplyMigrationsOnStartup { get; init; }

    public bool SeedSampleData { get; init; }
}
