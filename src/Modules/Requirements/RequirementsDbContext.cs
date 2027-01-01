using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace ChFactory.Requirements;

internal sealed class RequirementsDbContext(DbContextOptions<RequirementsDbContext> options) : DbContext(options)
{
    internal DbSet<Requisito> Requisitos => Set<Requisito>();
    internal DbSet<Evento> Eventos => Set<Evento>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Requisito>(e =>
        {
            e.ToTable("requisitos_requisitos");
            e.HasKey(x => x.Id);
            e.Property(x => x.Pergunta).IsRequired().HasMaxLength(1000);
            e.HasIndex(x => new { x.ProjetoId, x.Estado });
        });
        b.Entity<Evento>(e =>
        {
            e.ToTable("requisitos_eventos");
            e.HasKey(x => x.Id);
            e.HasIndex(x => new { x.Entidade, x.EntidadeId });
        });
    }
}

/// <summary>Usado só pelas ferramentas de migração do EF Core (dotnet ef).</summary>
internal sealed class RequirementsDbContextFactory : IDesignTimeDbContextFactory<RequirementsDbContext>
{
    public RequirementsDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<RequirementsDbContext>()
            .UseSqlite("Data Source=chfactory-design.db",
                s => s.MigrationsHistoryTable("__EFMigrationsHistory_Requirements"))
            .Options;
        return new RequirementsDbContext(options);
    }
}
