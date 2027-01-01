using ChFactory.Projects;
using Microsoft.EntityFrameworkCore;

namespace ChFactory.Requirements;

internal sealed class RequirementsService(RequirementsDbContext db, IProjectCatalog projetos) : IRequirementsService
{
    private static readonly string[] OrigensValidas = ["formulario", "rodada", "engenheiro"];
    private static RequisitoDto Map(Requisito r) => new(r.Id, r.ProjetoId, r.Pergunta, r.Resposta,
        r.Origem, r.Estado, r.CriadoEm, r.RespondidoEm, r.ArquivadoEm);

    private void RegistrarEvento(Guid id, string tipo) =>
        db.Eventos.Add(new Evento { Id = Guid.NewGuid(), Entidade = "Requisito", EntidadeId = id,
            Tipo = tipo, Data = DateTimeOffset.UtcNow });

    private static string Obrigatorio(string? valor, string campo) =>
        string.IsNullOrWhiteSpace(valor) ? throw new ValidacaoException($"{campo} é obrigatório.") : valor.Trim();

    private static string OrigemValida(string? origem)
    {
        origem = string.IsNullOrWhiteSpace(origem) ? "engenheiro" : origem.Trim().ToLowerInvariant();
        if (!OrigensValidas.Contains(origem))
            throw new ValidacaoException($"Origem inválida. Use: {string.Join(", ", OrigensValidas)}.");
        return origem;
    }

    private async Task GarantirProjetoAsync(Guid projetoId, CancellationToken ct)
    {
        if (!await projetos.ProjetoExisteAsync(projetoId, ct))
            throw new NaoEncontradoException("Projeto não encontrado (ou arquivado).");
    }

    public async Task<IReadOnlyList<RequisitoDto>> ListarAsync(Guid projetoId, bool incluirArquivados, CancellationToken ct = default)
    {
        await GarantirProjetoAsync(projetoId, ct);
        return (await db.Requisitos
            .Where(r => r.ProjetoId == projetoId && (incluirArquivados || r.ArquivadoEm == null))
            .ToListAsync(ct)).OrderBy(r => r.CriadoEm).Select(Map).ToList();
    }

    public async Task<IReadOnlyList<RequisitoDto>> ListarPendentesAsync(Guid projetoId, CancellationToken ct = default)
    {
        await GarantirProjetoAsync(projetoId, ct);
        return (await db.Requisitos
            .Where(r => r.ProjetoId == projetoId && r.ArquivadoEm == null && r.Estado == "perguntado")
            .ToListAsync(ct)).OrderBy(r => r.CriadoEm).Select(Map).ToList();
    }

    public async Task<RequisitoDto> CriarAsync(Guid projetoId, CriarRequisito dados, CancellationToken ct = default)
    {
        await GarantirProjetoAsync(projetoId, ct);
        var requisito = new Requisito { Id = Guid.NewGuid(), ProjetoId = projetoId,
            Pergunta = Obrigatorio(dados.Pergunta, "Pergunta"), Origem = OrigemValida(dados.Origem),
            Estado = "perguntado", CriadoEm = DateTimeOffset.UtcNow };
        db.Requisitos.Add(requisito);
        RegistrarEvento(requisito.Id, "perguntado");
        await db.SaveChangesAsync(ct);
        return Map(requisito);
    }

    private async Task<Requisito> ObterAsync(Guid id, CancellationToken ct) =>
        await db.Requisitos.FindAsync([id], ct) ?? throw new NaoEncontradoException("Requisito não encontrado.");

    public async Task<RequisitoDto> EditarAsync(Guid id, EditarRequisito dados, CancellationToken ct = default)
    {
        var requisito = await ObterAsync(id, ct);
        requisito.Pergunta = Obrigatorio(dados.Pergunta, "Pergunta");
        requisito.Origem = OrigemValida(dados.Origem);
        RegistrarEvento(id, "editado");
        await db.SaveChangesAsync(ct);
        return Map(requisito);
    }

    public async Task<RequisitoDto> ResponderAsync(Guid id, ResponderRequisito dados, CancellationToken ct = default)
    {
        var requisito = await ObterAsync(id, ct);
        requisito.Resposta = Obrigatorio(dados.Resposta, "Resposta");
        requisito.Estado = "respondido";
        requisito.RespondidoEm = DateTimeOffset.UtcNow;
        RegistrarEvento(id, "respondido");
        await db.SaveChangesAsync(ct);
        return Map(requisito);
    }

    public async Task<RequisitoDto> ArquivarAsync(Guid id, CancellationToken ct = default)
    {
        var requisito = await ObterAsync(id, ct);
        requisito.ArquivadoEm ??= DateTimeOffset.UtcNow;
        RegistrarEvento(id, "arquivado");
        await db.SaveChangesAsync(ct);
        return Map(requisito);
    }
}
