namespace ChFactory.Requirements;

public sealed record RequisitoDto(Guid Id, Guid ProjetoId, string Pergunta, string? Resposta,
    string Origem, string Estado, DateTimeOffset CriadoEm, DateTimeOffset? RespondidoEm,
    DateTimeOffset? ArquivadoEm);
public sealed record CriarRequisito(string Pergunta, string? Origem);
public sealed record EditarRequisito(string Pergunta, string? Origem);
public sealed record ResponderRequisito(string Resposta);

public interface IRequirementsService
{
    Task<IReadOnlyList<RequisitoDto>> ListarAsync(Guid projetoId, bool incluirArquivados, CancellationToken ct = default);
    Task<IReadOnlyList<RequisitoDto>> ListarPendentesAsync(Guid projetoId, CancellationToken ct = default);
    Task<RequisitoDto> CriarAsync(Guid projetoId, CriarRequisito dados, CancellationToken ct = default);
    Task<RequisitoDto> EditarAsync(Guid id, EditarRequisito dados, CancellationToken ct = default);
    Task<RequisitoDto> ResponderAsync(Guid id, ResponderRequisito dados, CancellationToken ct = default);
    Task<RequisitoDto> ArquivarAsync(Guid id, CancellationToken ct = default);
}
