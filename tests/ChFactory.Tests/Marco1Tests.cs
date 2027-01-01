using System.Net;
using System.Net.Http.Json;
using ChFactory.Projects;
using ChFactory.Requirements;
using Xunit;

namespace ChFactory.Tests;

public sealed class Marco1Tests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private readonly HttpClient _http = factory.CreateClient();
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private async Task<ProjetoDto> CriarProjeto1Async()
    {
        var clienteResp = await _http.PostAsJsonAsync("/api/clientes",
            new CriarCliente("Cliente de teste", null, null), Ct);
        clienteResp.EnsureSuccessStatusCode();
        var cliente = await clienteResp.Content.ReadFromJsonAsync<ClienteDto>(Ct);
        var projetoResp = await _http.PostAsJsonAsync("/api/projetos",
            new CriarProjeto(cliente!.Id, "Ch-factory", "Fábrica de apps local-first", "hallanbrito/Ch-factory"), Ct);
        projetoResp.EnsureSuccessStatusCode();
        return (await projetoResp.Content.ReadFromJsonAsync<ProjetoDto>(Ct))!;
    }

    [Fact]
    public async Task Saude_RespondeOk()
    {
        var resp = await _http.GetAsync("/api/saude", Ct);
        Assert.Equal(HttpStatusCode.OK, resp.StatusCode);
    }

    [Fact]
    public async Task Rf01_CadastrarEditarArquivarClienteEProjeto()
    {
        var projeto = await CriarProjeto1Async();
        Assert.Equal("levantamento", projeto.Estado);

        var editado = await _http.PutAsJsonAsync($"/api/projetos/{projeto.Id}",
            new EditarProjeto("Ch-factory", "Objetivo editado", "hallanbrito/Ch-factory"), Ct);
        editado.EnsureSuccessStatusCode();
        Assert.Equal("Objetivo editado", (await editado.Content.ReadFromJsonAsync<ProjetoDto>(Ct))!.Objetivo);

        var arquivado = await _http.PostAsync($"/api/projetos/{projeto.Id}/arquivar", null, Ct);
        arquivado.EnsureSuccessStatusCode();
        Assert.Equal("arquivado", (await arquivado.Content.ReadFromJsonAsync<ProjetoDto>(Ct))!.Estado);

        var lista = await _http.GetFromJsonAsync<List<ProjetoDto>>("/api/projetos", Ct);
        Assert.DoesNotContain(lista!, p => p.Id == projeto.Id);
    }

    [Fact]
    public async Task Rf01_RepoGitHubInvalido_EhRejeitado()
    {
        var clienteResp = await _http.PostAsJsonAsync("/api/clientes", new CriarCliente("C", null, null), Ct);
        var cliente = await clienteResp.Content.ReadFromJsonAsync<ClienteDto>(Ct);
        var resp = await _http.PostAsJsonAsync("/api/projetos",
            new CriarProjeto(cliente!.Id, "X", "Objetivo", "sem-barra"), Ct);
        Assert.Equal(HttpStatusCode.BadRequest, resp.StatusCode);
    }

    [Fact]
    public async Task Rf02_RegistrarResponderEListarPendentes()
    {
        var projeto = await CriarProjeto1Async();
        var r1 = await _http.PostAsJsonAsync($"/api/projetos/{projeto.Id}/requisitos",
            new CriarRequisito("Quem usa o app?", "engenheiro"), Ct);
        r1.EnsureSuccessStatusCode();
        var requisito1 = await r1.Content.ReadFromJsonAsync<RequisitoDto>(Ct);
        Assert.Equal("perguntado", requisito1!.Estado);

        await _http.PostAsJsonAsync($"/api/projetos/{projeto.Id}/requisitos",
            new CriarRequisito("Qual o prazo?", null), Ct);

        var pendentes = await _http.GetFromJsonAsync<List<RequisitoDto>>(
            $"/api/projetos/{projeto.Id}/requisitos/pendentes", Ct);
        Assert.Equal(2, pendentes!.Count);

        var respondido = await _http.PostAsJsonAsync($"/api/requisitos/{requisito1.Id}/responder",
            new ResponderRequisito("O engenheiro de software."), Ct);
        respondido.EnsureSuccessStatusCode();
        var dto = await respondido.Content.ReadFromJsonAsync<RequisitoDto>(Ct);
        Assert.Equal("respondido", dto!.Estado);
        Assert.NotNull(dto.RespondidoEm);

        pendentes = await _http.GetFromJsonAsync<List<RequisitoDto>>(
            $"/api/projetos/{projeto.Id}/requisitos/pendentes", Ct);
        Assert.Single(pendentes!);
        Assert.Equal("Qual o prazo?", pendentes![0].Pergunta);
    }

    [Fact]
    public async Task Rf02_ProjetoInexistente_Retorna404()
    {
        var resp = await _http.PostAsJsonAsync($"/api/projetos/{Guid.NewGuid()}/requisitos",
            new CriarRequisito("Pergunta?", null), Ct);
        Assert.Equal(HttpStatusCode.NotFound, resp.StatusCode);
    }
}
