using ChFactory.Projects;
using ChFactory.Requirements;
using Microsoft.Data.Sqlite;

var builder = WebApplication.CreateBuilder(args);

// Painel do engenheiro: só loopback, nunca exposto (ADR-005 / 06-SEGURANCA).
var porta = Environment.GetEnvironmentVariable("CHFACTORY_PORT") ?? "5080";
if (!builder.Environment.IsEnvironment("Testing"))
    builder.WebHost.UseUrls($"http://127.0.0.1:{porta}");

var dbPath = Environment.GetEnvironmentVariable("CHFACTORY_DB_PATH")
    ?? Path.Combine(Directory.GetCurrentDirectory(), "data", "chfactory.db");
Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(dbPath))!);
var connectionString = new SqliteConnectionStringBuilder { DataSource = dbPath }.ToString();

builder.Services.AddProjectsModule(connectionString);
builder.Services.AddRequirementsModule(connectionString);

var app = builder.Build();

// Migrações versionadas de cada módulo no mesmo arquivo SQLite + modo WAL.
await app.Services.MigrateProjectsModuleAsync();
await app.Services.MigrateRequirementsModuleAsync();
await using (var conexao = new SqliteConnection(connectionString))
{
    await conexao.OpenAsync();
    await using var cmd = conexao.CreateCommand();
    cmd.CommandText = "PRAGMA journal_mode=WAL;";
    await cmd.ExecuteNonQueryAsync();
}

app.Use(async (context, next) =>
{
    try { await next(); }
    catch (ValidacaoException ex) { await Results.BadRequest(new { erro = ex.Message }).ExecuteAsync(context); }
    catch (NaoEncontradoException ex) { await Results.NotFound(new { erro = ex.Message }).ExecuteAsync(context); }
});

app.MapGet("/api/saude", () => Results.Ok(new { status = "ok", marco = 1 }));
app.MapProjectsEndpoints();
app.MapRequirementsEndpoints();

// UI Angular compilada (wwwroot) quando presente; em dev sem build, a API responde sozinha.
var indexHtml = Path.Combine(app.Environment.WebRootPath ?? "wwwroot", "index.html");
if (File.Exists(indexHtml))
{
    app.UseDefaultFiles();
    app.UseStaticFiles();
    app.MapFallbackToFile("index.html");
}
else
{
    app.MapGet("/", () => Results.Text(
        "Ch-factory API (Marco 1) no ar. UI Angular ainda não compilada: rode o comando único da raiz (run.sh/run.ps1)."));
}

app.Run();

public partial class Program { }
