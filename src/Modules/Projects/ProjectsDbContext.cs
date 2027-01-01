using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace ChFactory.Projects;

internal sealed class ProjectsDbContext(DbContextOptions<ProjectsDbContext> options) : DbContext(options)
{
    internal DbSet<Cliente> Clientes => Set<Cliente>();
    internal DbSet<Projeto> Projetos => Set<Projeto>();
    internal DbSet<Evento> Eventos => Set<Evento>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Cliente>(e =>
        {
            e.ToTable("projetos_clientes");
            e.HasKey(x => x.Id);
            e.Property(x => x.Nome).IsRequired().HasMaxLength(200);
        });
        b.Entity<Projeto>(e =>
        {
            e.ToTable("projetos_projetos");
            e.HasKey(x => x.Id);
            e.Property(x => x.Nome).IsRequired().HasMaxLength(200);
            e.Property(x => x.Objetivo).IsRequired().HasMaxLength(500);
            e.HasOne(x => x.Cliente).WithMany().HasForeignKey(x => x.ClienteId)
             .OnDelete(DeleteBehavior.Restrict);
        });
        b.Entity<Evento>(e =>
        {
            e.ToTable("projetos_eventos");
            e.HasKey(x => x.Id);
            e.HasIndex(x => new { x.Entidade, x.EntidadeId });
        });
    }
}

/// <summary>Usado só pelas ferramentas de migração do EF Core (dotnet ef).</summary>
internal sealed class ProjectsDbContextFactory : IDesignTimeDbContextFactory<ProjectsDbContext>
{
    public ProjectsDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<ProjectsDbContext>()
            .UseSqlite("Data Source=chfactory-design.db",
                s => s.MigrationsHistoryTable("__EFMigrationsHistory_Projects"))
            .Options;
        return new ProjectsDbContext(options);
    }
}
