using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;

namespace ChFactory.Projects;

internal sealed partial class ProjectsService(ProjectsDbContext db) : IProjectsService
{
    [GeneratedRegex(@"^[A-Za-z0-9_.-]+/[A-Za-z0-9_.-]+$")]
    private static partial Regex RepoRegex();

    private static ClienteDto Map(Cliente c) => new(c.Id, c.Nome, c.Contato, c.Observacoes, c.CriadoEm, c.ArquivadoEm);
    private static ProjetoDto Map(Projeto p) => new(p.Id, p.ClienteId, p.Nome, p.Objetivo, p.RepositorioGitHub, p.Estado, p.CriadoEm, p.ArquivadoEm);

    private void RegistrarEvento(string entidade, Guid id, string tipo, string? detalhes = null) =>
        db.Eventos.Add(new Evento { Id = Guid.NewGuid(), Entidade = entidade, EntidadeId = id, Tipo = tipo, Data = DateTimeOffset.UtcNow, Detalhes = detalhes });

    private static string Obrigatorio(string? valor, string campo) =>
        string.IsNullOrWhiteSpace(valor) ? throw new ValidacaoException($"{campo} é obrigatório.") : valor.Trim();

    private static string? RepoValido(string? repo)
    {
        if (string.IsNullOrWhiteSpace(repo)) return null;
        repo = repo.Trim();
        if (!RepoRegex().IsMatch(repo))
            throw new ValidacaoException("Repositório GitHub deve estar no formato owner/repo.");
        return repo;
    }

    public async Task<IReadOnlyList<ClienteDto>> ListarClientesAsync(bool incluirArquivados, CancellationToken ct = default) =>
        (await db.Clientes.Where(c => incluirArquivados || c.ArquivadoEm == null)
            .ToListAsync(ct)).OrderBy(c => c.CriadoEm).Select(Map).ToList();

    public async Task<ClienteDto> CriarClienteAsync(CriarCliente dados, CancellationToken ct = default)
    {
        var cliente = new Cliente { Id = Guid.NewGuid(), Nome = Obrigatorio(dados.Nome, "Nome"),
            Contato = dados.Contato?.Trim(), Observacoes = dados.Observacoes?.Trim(), CriadoEm = DateTimeOffset.UtcNow };
        db.Clientes.Add(cliente);
        RegistrarEvento("Cliente", cliente.Id, "criado");
        await db.SaveChangesAsync(ct);
        return Map(cliente);
    }

    private async Task<Cliente> ObterClienteAsync(Guid id, CancellationToken ct) =>
        await db.Clientes.FindAsync([id], ct) ?? throw new NaoEncontradoException("Cliente não encontrado.");

    public async Task<ClienteDto> EditarClienteAsync(Guid id, EditarCliente dados, CancellationToken ct = default)
    {
        var cliente = await ObterClienteAsync(id, ct);
        cliente.Nome = Obrigatorio(dados.Nome, "Nome");
        cliente.Contato = dados.Contato?.Trim();
        cliente.Observacoes = dados.Observacoes?.Trim();
        RegistrarEvento("Cliente", id, "editado");
        await db.SaveChangesAsync(ct);
        return Map(cliente);
    }

    public async Task<ClienteDto> ArquivarClienteAsync(Guid id, CancellationToken ct = default)
    {
        var cliente = await ObterClienteAsync(id, ct);
        cliente.ArquivadoEm ??= DateTimeOffset.UtcNow;
        RegistrarEvento("Cliente", id, "arquivado");
        await db.SaveChangesAsync(ct);
        return Map(cliente);
    }

    public async Task<IReadOnlyList<ProjetoDto>> ListarProjetosAsync(Guid? clienteId, bool incluirArquivados, CancellationToken ct = default) =>
        (await db.Projetos.Where(p => (incluirArquivados || p.ArquivadoEm == null)
                && (clienteId == null || p.ClienteId == clienteId))
            .ToListAsync(ct)).OrderBy(p => p.CriadoEm).Select(Map).ToList();

    public async Task<ProjetoDto> CriarProjetoAsync(CriarProjeto dados, CancellationToken ct = default)
    {
        var cliente = await ObterClienteAsync(dados.ClienteId, ct);
        if (cliente.ArquivadoEm is not null)
            throw new ValidacaoException("Cliente arquivado não recebe projeto novo.");
        var projeto = new Projeto { Id = Guid.NewGuid(), ClienteId = dados.ClienteId,
            Nome = Obrigatorio(dados.Nome, "Nome"), Objetivo = Obrigatorio(dados.Objetivo, "Objetivo"),
            RepositorioGitHub = RepoValido(dados.RepositorioGitHub), Estado = "levantamento",
            CriadoEm = DateTimeOffset.UtcNow };
        db.Projetos.Add(projeto);
        RegistrarEvento("Projeto", projeto.Id, "criado");
        await db.SaveChangesAsync(ct);
        return Map(projeto);
    }

    private async Task<Projeto> ObterProjetoAsync(Guid id, CancellationToken ct) =>
        await db.Projetos.FindAsync([id], ct) ?? throw new NaoEncontradoException("Projeto não encontrado.");

    public async Task<ProjetoDto> EditarProjetoAsync(Guid id, EditarProjeto dados, CancellationToken ct = default)
    {
        var projeto = await ObterProjetoAsync(id, ct);
        projeto.Nome = Obrigatorio(dados.Nome, "Nome");
        projeto.Objetivo = Obrigatorio(dados.Objetivo, "Objetivo");
        projeto.RepositorioGitHub = RepoValido(dados.RepositorioGitHub);
        RegistrarEvento("Projeto", id, "editado");
        await db.SaveChangesAsync(ct);
        return Map(projeto);
    }

    public async Task<ProjetoDto> ArquivarProjetoAsync(Guid id, CancellationToken ct = default)
    {
        var projeto = await ObterProjetoAsync(id, ct);
        projeto.ArquivadoEm ??= DateTimeOffset.UtcNow;
        projeto.Estado = "arquivado";
        RegistrarEvento("Projeto", id, "arquivado");
        await db.SaveChangesAsync(ct);
        return Map(projeto);
    }

    public Task<bool> ProjetoExisteAsync(Guid projetoId, CancellationToken ct = default) =>
        db.Projetos.AnyAsync(p => p.Id == projetoId && p.ArquivadoEm == null, ct);
}
