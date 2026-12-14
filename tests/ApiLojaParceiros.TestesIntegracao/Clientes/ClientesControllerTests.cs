
using System.Net;
using System.Net.Http.Json;
using ApiLojaParceiros.Aplicacao.Idempotencia;
using ApiLojaParceiros.TestesIntegracao.Infraestrutura;
using Xunit;

namespace ApiLojaParceiros.TestesIntegracao.Clientes;

public class ClientesControllerTests
    : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public ClientesControllerTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    private static object CriarClienteValido() => new
    {
        Nome = "Cliente Teste",
        Email = $"cliente{Guid.NewGuid():N}@teste.com",
        CPF = "12345678901",
        Telefone = "11999999999"
    };

    [Fact]
    public async Task CriarCliente_DadosValidos_DeveRetornarCreated()
    {
        var response = await _client.PostAsJsonAsync(
            "/api/clientes",
            CriarClienteValido());

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task ObterCliente_IdInexistente_DeveRetornarNotFound()
    {
        var id = Guid.NewGuid();

        var response = await _client.GetAsync($"/api/clientes/{id}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }


    [Fact]
    public async Task ObterCliente_ClienteExistente_DeveRetornarOk()
    {
        // Arrange: cria o cliente
        var criacao = await _client.PostAsJsonAsync(
            "/api/clientes",
            CriarClienteValido());

        var conteudoCriacao = await criacao.Content.ReadAsStringAsync();

        Assert.True(
            criacao.StatusCode == HttpStatusCode.Created,
            $"Falha ao criar cliente. Status: {criacao.StatusCode}. " +
            $"Resposta: {conteudoCriacao}");

        var clienteCriado =
            await criacao.Content.ReadFromJsonAsync<ClienteCriadoResponse>();

        Assert.NotNull(clienteCriado);

        // Act: consulta o cliente criado
        var consulta = await _client.GetAsync(
            $"/api/clientes/{clienteCriado.Id}");

        var conteudoConsulta = await consulta.Content.ReadAsStringAsync();

        // Assert
        Assert.True(
            consulta.StatusCode == HttpStatusCode.OK,
            $"Cliente não encontrado. ID: {clienteCriado.Id}. " +
            $"Status: {consulta.StatusCode}. " +
            $"Resposta: {conteudoConsulta}. " +
            $"Location: {criacao.Headers.Location}");
    }


    [Fact]
    public async Task CriarCliente_DadosInvalidos_DeveRetornarBadRequest()
    {
        var cliente = new
        {
            Nome = "",
            Email = "email-invalido",
            CPF = "",
            Telefone = ""
        };

        var response = await _client.PostAsJsonAsync(
            "/api/clientes",
            cliente);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task CriarCliente_MesmaChaveIdempotencia_DeveRetornarOMesmoRecurso()
    {
        var chave = Guid.NewGuid().ToString("N");
        var dados = CriarClienteValido();

        using var primeira = CriarRequisicaoComIdempotencia(dados, chave);
        using var segunda = CriarRequisicaoComIdempotencia(dados, chave);

        var primeiraResposta = await _client.SendAsync(primeira);
        var segundaResposta = await _client.SendAsync(segunda);

        Assert.Equal(HttpStatusCode.Created, primeiraResposta.StatusCode);
        Assert.Equal(HttpStatusCode.Created, segundaResposta.StatusCode);

        var primeiro = await primeiraResposta.Content.ReadFromJsonAsync<ClienteCriadoResponse>();
        var segundo = await segundaResposta.Content.ReadFromJsonAsync<ClienteCriadoResponse>();

        Assert.NotNull(primeiro);
        Assert.NotNull(segundo);
        Assert.Equal(primeiro.Id, segundo.Id);
    }

    [Fact]
    public async Task CriarCliente_MesmaChaveComPayloadDiferente_DeveRetornarConflict()
    {
        var chave = Guid.NewGuid().ToString("N");

        using var primeira = CriarRequisicaoComIdempotencia(CriarClienteValido(), chave);
        using var segunda = CriarRequisicaoComIdempotencia(CriarClienteValido(), chave);

        var primeiraResposta = await _client.SendAsync(primeira);
        var segundaResposta = await _client.SendAsync(segunda);

        Assert.Equal(HttpStatusCode.Created, primeiraResposta.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, segundaResposta.StatusCode);
    }

    private HttpRequestMessage CriarRequisicaoComIdempotencia(
        object dados,
        string chave)
    {
        var requisicao = new HttpRequestMessage(HttpMethod.Post, "/api/clientes")
        {
            Content = JsonContent.Create(dados)
        };

        requisicao.Headers.TryAddWithoutValidation(
            CabecalhosIdempotencia.IdempotencyKey,
            chave);

        return requisicao;
    }

    private sealed class ClienteCriadoResponse
    {
        public Guid Id { get; set; }
    }
}
