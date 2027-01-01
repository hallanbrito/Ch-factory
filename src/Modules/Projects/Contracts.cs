namespace ChFactory.Projects;

public sealed record ClienteDto(Guid Id, string Nome, string? Contato, string? Observacoes,
    DateTimeOffset CriadoEm, DateTimeOffset? ArquivadoEm);
public sealed record CriarCliente(string Nome, string? Contato, string? Observacoes);
public sealed record EditarCliente(string Nome, string? Contato, string? Observacoes);

public sealed record ProjetoDto(Guid Id, Guid ClienteId, string Nome, string Objetivo,
    string? RepositorioGitHub, string Estado, DateTimeOffset CriadoEm, DateTimeOffset? ArquivadoEm);
public sealed record CriarProjeto(Guid ClienteId, string Nome, string Objetivo, string? RepositorioGitHub);
public sealed record EditarProjeto(string Nome, string Objetivo, string? RepositorioGitHub);

public sealed class ValidacaoException(string mensagem) : Exception(mensagem);
public sealed class NaoEncontradoException(string mensagem) : Exception(mensagem);

/// <summary>Contrato público para outros módulos validarem um projeto sem tocar nas tabelas deste módulo.</summary>
public interface IProjectCatalog
{
    Task<bool> ProjetoExisteAsync(Guid projetoId, CancellationToken ct = default);
}

public interface IProjectsService : IProjectCatalog
{
    Task<IReadOnlyList<ClienteDto>> ListarClientesAsync(bool incluirArquivados, CancellationToken ct = default);
    Task<ClienteDto> CriarClienteAsync(CriarCliente dados, CancellationToken ct = default);
    Task<ClienteDto> EditarClienteAsync(Guid id, EditarCliente dados, CancellationToken ct = default);
    Task<ClienteDto> ArquivarClienteAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<ProjetoDto>> ListarProjetosAsync(Guid? clienteId, bool incluirArquivados, CancellationToken ct = default);
    Task<ProjetoDto> CriarProjetoAsync(CriarProjeto dados, CancellationToken ct = default);
    Task<ProjetoDto> EditarProjetoAsync(Guid id, EditarProjeto dados, CancellationToken ct = default);
    Task<ProjetoDto> ArquivarProjetoAsync(Guid id, CancellationToken ct = default);
}
