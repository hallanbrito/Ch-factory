using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace ChFactory.Requirements;

public static class RequirementsModule
{
    public static IServiceCollection AddRequirementsModule(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<RequirementsDbContext>(o => o.UseSqlite(connectionString,
            s => s.MigrationsHistoryTable("__EFMigrationsHistory_Requirements")));
        services.AddScoped<IRequirementsService, RequirementsService>();
        return services;
    }

    public static async Task MigrateRequirementsModuleAsync(this IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<RequirementsDbContext>();
        await db.Database.MigrateAsync();
    }

    public static IEndpointRouteBuilder MapRequirementsEndpoints(this IEndpointRouteBuilder app)
    {
        var porProjeto = app.MapGroup("/api/projetos/{projetoId:guid}/requisitos");
        porProjeto.MapGet("/", async (IRequirementsService s, Guid projetoId, bool? arquivados, CancellationToken ct) =>
            Results.Ok(await s.ListarAsync(projetoId, arquivados ?? false, ct)));
        porProjeto.MapGet("/pendentes", async (IRequirementsService s, Guid projetoId, CancellationToken ct) =>
            Results.Ok(await s.ListarPendentesAsync(projetoId, ct)));
        porProjeto.MapPost("/", async (IRequirementsService s, Guid projetoId, CriarRequisito dados, CancellationToken ct) =>
            Results.Created($"/api/projetos/{projetoId}/requisitos", await s.CriarAsync(projetoId, dados, ct)));

        var requisitos = app.MapGroup("/api/requisitos");
        requisitos.MapPut("/{id:guid}", async (IRequirementsService s, Guid id, EditarRequisito dados, CancellationToken ct) =>
            Results.Ok(await s.EditarAsync(id, dados, ct)));
        requisitos.MapPost("/{id:guid}/responder", async (IRequirementsService s, Guid id, ResponderRequisito dados, CancellationToken ct) =>
            Results.Ok(await s.ResponderAsync(id, dados, ct)));
        requisitos.MapPost("/{id:guid}/arquivar", async (IRequirementsService s, Guid id, CancellationToken ct) =>
            Results.Ok(await s.ArquivarAsync(id, ct)));
        return app;
    }
}
