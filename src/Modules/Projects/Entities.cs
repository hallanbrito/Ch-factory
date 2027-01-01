namespace ChFactory.Projects;

internal sealed class Cliente
{
    public Guid Id { get; set; }
    public string Nome { get; set; } = "";
    public string? Contato { get; set; }
    public string? Observacoes { get; set; }
    public DateTimeOffset CriadoEm { get; set; }
    public DateTimeOffset? ArquivadoEm { get; set; }
}

internal sealed class Projeto
{
    public Guid Id { get; set; }
    public Guid ClienteId { get; set; }
    public Cliente? Cliente { get; set; }
    public string Nome { get; set; } = "";
    public string Objetivo { get; set; } = "";
    public string? RepositorioGitHub { get; set; }
    public string Estado { get; set; } = "levantamento";
    public DateTimeOffset CriadoEm { get; set; }
    public DateTimeOffset? ArquivadoEm { get; set; }
}

internal sealed class Evento
{
    public Guid Id { get; set; }
    public string Entidade { get; set; } = "";
    public Guid EntidadeId { get; set; }
    public string Tipo { get; set; } = "";
    public string Ator { get; set; } = "engenheiro";
    public DateTimeOffset Data { get; set; }
    public string? Detalhes { get; set; }
}
