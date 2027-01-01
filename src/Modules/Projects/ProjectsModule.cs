using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace ChFactory.Projects;

public static class ProjectsModule
{
    public static IServiceCollection AddProjectsModule(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<ProjectsDbContext>(o => o.UseSqlite(connectionString,
            s => s.MigrationsHistoryTable("__EFMigrationsHistory_Projects")));
        services.AddScoped<IProjectsService, ProjectsService>();
        services.AddScoped<IProjectCatalog>(sp => sp.GetRequiredService<IProjectsService>());
        return services;
    }

    public static async Task MigrateProjectsModuleAsync(this IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ProjectsDbContext>();
        await db.Database.MigrateAsync();
    }

    public static IEndpointRouteBuilder MapProjectsEndpoints(this IEndpointRouteBuilder app)
    {
        var clientes = app.MapGroup("/api/clientes");
        clientes.MapGet("/", async (IProjectsService s, bool? arquivados, CancellationToken ct) =>
            Results.Ok(await s.ListarClientesAsync(arquivados ?? false, ct)));
        clientes.MapPost("/", async (IProjectsService s, CriarCliente dados, CancellationToken ct) =>
            Results.Created("/api/clientes", await s.CriarClienteAsync(dados, ct)));
        clientes.MapPut("/{id:guid}", async (IProjectsService s, Guid id, EditarCliente dados, CancellationToken ct) =>
            Results.Ok(await s.EditarClienteAsync(id, dados, ct)));
        clientes.MapPost("/{id:guid}/arquivar", async (IProjectsService s, Guid id, CancellationToken ct) =>
            Results.Ok(await s.ArquivarClienteAsync(id, ct)));

        var projetos = app.MapGroup("/api/projetos");
        projetos.MapGet("/", async (IProjectsService s, Guid? clienteId, bool? arquivados, CancellationToken ct) =>
            Results.Ok(await s.ListarProjetosAsync(clienteId, arquivados ?? false, ct)));
        projetos.MapPost("/", async (IProjectsService s, CriarProjeto dados, CancellationToken ct) =>
            Results.Created("/api/projetos", await s.CriarProjetoAsync(dados, ct)));
        projetos.MapPut("/{id:guid}", async (IProjectsService s, Guid id, EditarProjeto dados, CancellationToken ct) =>
            Results.Ok(await s.EditarProjetoAsync(id, dados, ct)));
        projetos.MapPost("/{id:guid}/arquivar", async (IProjectsService s, Guid id, CancellationToken ct) =>
            Results.Ok(await s.ArquivarProjetoAsync(id, ct)));
        return app;
    }
}
