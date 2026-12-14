
using System.Net;
using System.Net.Http.Json;
using ApiLojaParceiros.Aplicacao.Idempotencia;
using ApiLojaParceiros.TestesIntegracao.Infraestrutura;
using Xunit;

namespace ApiLojaParceiros.TestesIntegracao.Produtos;

public class ProdutosControllerTests
    : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public ProdutosControllerTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    private static object CriarProdutoValido() => new
    {
        Nome = "Produto Teste",
        Descricao = "Descrição do produto de teste",
        Preco = 99.90m,
        Estoque = 20
    };

    [Fact]
    public async Task CriarProduto_DadosValidos_DeveRetornarCreated()
    {
        // Arrange
        var produto = new
        {
            Nome = "Notebook",
            Descricao = "Notebook para teste",
            Preco = 3500m,
            Estoque = 10
        };

        // Act
        var response = await _client.PostAsJsonAsync(
            "/api/produtos", produto);

        var conteudo = await response.Content.ReadAsStringAsync();

        // Assert
        Assert.True(
            response.StatusCode == HttpStatusCode.Created,
            $"Esperado 201 Created, recebido {(int)response.StatusCode}. Resposta: {conteudo}");
    }

    [Fact]
    public async Task ObterProduto_IdInexistente_DeveRetornarNotFound()
    {
        var id = Guid.NewGuid();

        var response = await _client.GetAsync($"/api/produtos/{id}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task ObterProduto_ProdutoExistente_DeveRetornarOk()
    {
        var criacao = await _client.PostAsJsonAsync(
            "/api/produtos",
            CriarProdutoValido());

        Assert.Equal(HttpStatusCode.Created, criacao.StatusCode);

        var produtoCriado =
            await criacao.Content.ReadFromJsonAsync<ProdutoCriadoResponse>();

        Assert.NotNull(produtoCriado);

        var consulta = await _client.GetAsync(
            $"/api/produtos/{produtoCriado.Id}");

        Assert.Equal(HttpStatusCode.OK, consulta.StatusCode);
    }

    [Fact]
    public async Task ListarProdutos_DeveRetornarOk()
    {
        var response = await _client.GetAsync("/api/produtos");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task CriarProduto_DadosInvalidos_DeveRetornarBadRequest()
    {
        var produto = new
        {
            Nome = "",
            Descricao = "",
            Preco = 0m,
            Estoque = -1
        };

        var response = await _client.PostAsJsonAsync(
            "/api/produtos",
            produto);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task DesativarProduto_ProdutoExistente_DeveRetornarNoContent()
    {
        var criacao = await _client.PostAsJsonAsync(
            "/api/produtos",
            CriarProdutoValido());

        Assert.Equal(HttpStatusCode.Created, criacao.StatusCode);

        var produtoCriado =
            await criacao.Content.ReadFromJsonAsync<ProdutoCriadoResponse>();

        Assert.NotNull(produtoCriado);

        var desativacao = await _client.DeleteAsync(
            $"/api/produtos/{produtoCriado.Id}");

        Assert.Equal(HttpStatusCode.NoContent, desativacao.StatusCode);
    }

    [Fact]
    public async Task CriarProduto_MesmaChaveIdempotencia_DeveRetornarOMesmoRecurso()
    {
        var chave = Guid.NewGuid().ToString("N");
        var dados = CriarProdutoValido();

        using var primeira = CriarRequisicaoComIdempotencia(dados, chave);
        using var segunda = CriarRequisicaoComIdempotencia(dados, chave);

        var primeiraResposta = await _client.SendAsync(primeira);
        var segundaResposta = await _client.SendAsync(segunda);

        Assert.Equal(HttpStatusCode.Created, primeiraResposta.StatusCode);
        Assert.Equal(HttpStatusCode.Created, segundaResposta.StatusCode);

        var primeiro = await primeiraResposta.Content.ReadFromJsonAsync<ProdutoCriadoResponse>();
        var segundo = await segundaResposta.Content.ReadFromJsonAsync<ProdutoCriadoResponse>();

        Assert.NotNull(primeiro);
        Assert.NotNull(segundo);
        Assert.Equal(primeiro.Id, segundo.Id);
    }

    private HttpRequestMessage CriarRequisicaoComIdempotencia(
        object dados,
        string chave)
    {
        var requisicao = new HttpRequestMessage(HttpMethod.Post, "/api/produtos")
        {
            Content = JsonContent.Create(dados)
        };

        requisicao.Headers.TryAddWithoutValidation(
            CabecalhosIdempotencia.IdempotencyKey,
            chave);

        return requisicao;
    }

    private sealed class ProdutoCriadoResponse
    {
        public Guid Id { get; set; }
    }
}
