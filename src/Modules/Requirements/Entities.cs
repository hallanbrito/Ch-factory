namespace ChFactory.Requirements;

internal sealed class Requisito
{
    public Guid Id { get; set; }
    // Vínculo lógico com Projeto: sem FK física entre módulos; existência validada via IProjectCatalog.
    public Guid ProjetoId { get; set; }
    public string Pergunta { get; set; } = "";
    public string? Resposta { get; set; }
    public string Origem { get; set; } = "engenheiro";
    public string Estado { get; set; } = "perguntado";
    public DateTimeOffset CriadoEm { get; set; }
    public DateTimeOffset? RespondidoEm { get; set; }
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
