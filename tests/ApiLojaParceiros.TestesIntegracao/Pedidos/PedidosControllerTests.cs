
using System.Net;
using System.Net.Http.Json;
using ApiLojaParceiros.Aplicacao.Idempotencia;
using ApiLojaParceiros.TestesIntegracao.Infraestrutura;
using Xunit;

namespace ApiLojaParceiros.TestesIntegracao.Pedidos;

public class PedidosControllerTests
    : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public PedidosControllerTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    private async Task<Guid> CriarClienteAsync()
    {
        var cliente = new
        {
            Nome = "Cliente Teste",
            Email = $"cliente{Guid.NewGuid():N}@teste.com",
            CPF = "12345678901",
            Telefone = "11999999999"
        };

        var response = await _client.PostAsJsonAsync(
            "/api/clientes", cliente);

        await ValidarRespostaAsync(
            response,
            HttpStatusCode.Created,
            "Criar cliente");

        var resultado =
            await response.Content.ReadFromJsonAsync<IdResponse>();

        Assert.NotNull(resultado);

        return resultado.Id;
    }

    private async Task<Guid> CriarProdutoAsync(int estoque = 20)
    {
        var produto = new
        {
            Nome = "Produto Teste",
            Descricao = "Produto para teste de integração",
            Preco = 100m,
            Estoque = estoque
        };

        var response = await _client.PostAsJsonAsync(
            "/api/produtos", produto);

        await ValidarRespostaAsync(
            response,
            HttpStatusCode.Created,
            "Criar produto");

        var resultado =
            await response.Content.ReadFromJsonAsync<IdResponse>();

        Assert.NotNull(resultado);

        return resultado.Id;
    }

    private async Task<Guid> CriarPedidoAsync(
        Guid clienteId,
        Guid produtoId,
        int quantidade = 1)
    {
        var pedido = new
        {
            ClienteId = clienteId,
            Itens = new[]
            {
            new
            {
                ProdutoId = produtoId,
                Quantidade = quantidade
            }
        }
        };

        var response = await _client.PostAsJsonAsync(
            "/api/pedidos", pedido);

        await ValidarRespostaAsync(
            response,
            HttpStatusCode.Created,
            "Criar pedido");

        var resultado =
            await response.Content.ReadFromJsonAsync<IdResponse>();

        Assert.NotNull(resultado);

        return resultado.Id;
    }

    [Fact]
    public async Task CriarPedido_DadosValidos_DeveRetornarCreated()
    {
        var clienteId = await CriarClienteAsync();
        var produtoId = await CriarProdutoAsync();

        var pedido = new
        {
            ClienteId = clienteId,
            Itens = new[]
            {
                new { ProdutoId = produtoId, Quantidade = 2 }
            }
        };

        var response = await _client.PostAsJsonAsync(
            "/api/pedidos", pedido);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task CriarPedido_MesmaChaveIdempotencia_DeveRetornarOMesmoRecurso()
    {
        var clienteId = await CriarClienteAsync();
        var produtoId = await CriarProdutoAsync();
        var chave = Guid.NewGuid().ToString("N");

        var pedido = new
        {
            ClienteId = clienteId,
            Itens = new[]
            {
                new { ProdutoId = produtoId, Quantidade = 2 }
            }
        };

        using var primeira = CriarRequisicaoComIdempotencia(pedido, chave);
        using var segunda = CriarRequisicaoComIdempotencia(pedido, chave);

        var primeiraResposta = await _client.SendAsync(primeira);
        var segundaResposta = await _client.SendAsync(segunda);

        Assert.Equal(HttpStatusCode.Created, primeiraResposta.StatusCode);
        Assert.Equal(HttpStatusCode.Created, segundaResposta.StatusCode);

        var primeiro = await primeiraResposta.Content.ReadFromJsonAsync<IdResponse>();
        var segundo = await segundaResposta.Content.ReadFromJsonAsync<IdResponse>();

        Assert.NotNull(primeiro);
        Assert.NotNull(segundo);
        Assert.Equal(primeiro.Id, segundo.Id);
    }

    [Fact]
    public async Task ObterPedido_IdInexistente_DeveRetornarNotFound()
    {
        var response = await _client.GetAsync(
            $"/api/pedidos/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task ObterPedido_PedidoExistente_DeveRetornarOk()
    {
        var clienteId = await CriarClienteAsync();
        var produtoId = await CriarProdutoAsync();

        var pedidoId = await CriarPedidoAsync(clienteId, produtoId);

        var response = await _client.GetAsync(
            $"/api/pedidos/{pedidoId}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task ListarPedidos_DeveRetornarOk()
    {
        var response = await _client.GetAsync("/api/pedidos");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task FluxoPedido_ConfirmarEnviarEntregar_DeveRetornarNoContent()
    {
        var clienteId = await CriarClienteAsync();
        var produtoId = await CriarProdutoAsync();

        var pedidoId = await CriarPedidoAsync(clienteId, produtoId);

        var confirmacao = await _client.PatchAsync(
            $"/api/pedidos/{pedidoId}/confirmar", null);

        Assert.Equal(HttpStatusCode.NoContent, confirmacao.StatusCode);

        var envio = await _client.PatchAsync(
            $"/api/pedidos/{pedidoId}/enviar", null);

        Assert.Equal(HttpStatusCode.NoContent, envio.StatusCode);

        var entrega = await _client.PatchAsync(
            $"/api/pedidos/{pedidoId}/entregar", null);

        Assert.Equal(HttpStatusCode.NoContent, entrega.StatusCode);
    }

    [Fact]
    public async Task CancelarPedido_Pendente_DeveRetornarNoContent()
    {
        var clienteId = await CriarClienteAsync();
        var produtoId = await CriarProdutoAsync();

        var pedidoId = await CriarPedidoAsync(clienteId, produtoId);

        var response = await _client.PatchAsync(
            $"/api/pedidos/{pedidoId}/cancelar", null);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }

  
[Fact]
public async Task CancelarPedido_Enviado_DeveRetornarConflict()
    {
        // Arrange
        var clienteId = await CriarClienteAsync();
        var produtoId = await CriarProdutoAsync();

        var pedidoId = await CriarPedidoAsync(
            clienteId,
            produtoId);

        // Act - Confirmar pedido
        var confirmacao = await _client.PatchAsync(
            $"/api/pedidos/{pedidoId}/confirmar", null);

        await ValidarRespostaAsync(
            confirmacao,
            HttpStatusCode.NoContent,
            "Confirmar pedido");

        // Act - Enviar pedido
        var envio = await _client.PatchAsync(
            $"/api/pedidos/{pedidoId}/enviar", null);

        await ValidarRespostaAsync(
            envio,
            HttpStatusCode.NoContent,
            "Enviar pedido");

        // Act - Tentar cancelar pedido enviado
        var cancelamento = await _client.PatchAsync(
            $"/api/pedidos/{pedidoId}/cancelar", null);

        // Assert
        await ValidarRespostaAsync(
            cancelamento,
            HttpStatusCode.Conflict,
            "Cancelar pedido enviado");
    }



[Fact]
public async Task ConfirmarPedido_EstoqueInsuficiente_DeveRetornarConflict()
    {
        // Arrange
        var clienteId = await CriarClienteAsync();
        var produtoId = await CriarProdutoAsync(estoque: 1);

        var primeiroPedidoId = await CriarPedidoAsync(
            clienteId, produtoId, quantidade: 1);

        var segundoPedidoId = await CriarPedidoAsync(
            clienteId, produtoId, quantidade: 1);

        // Act - Primeiro pedido consome o estoque disponível.
        var primeiraConfirmacao = await _client.PatchAsync(
            $"/api/pedidos/{primeiroPedidoId}/confirmar", null);

        await ValidarRespostaAsync(
            primeiraConfirmacao,
            HttpStatusCode.NoContent,
            "Confirmar primeiro pedido");

        // Act - Segundo pedido tenta consumir estoque inexistente.
        var segundaConfirmacao = await _client.PatchAsync(
            $"/api/pedidos/{segundoPedidoId}/confirmar", null);

        // Assert
        await ValidarRespostaAsync(
            segundaConfirmacao,
            HttpStatusCode.Conflict,
            "Confirmar segundo pedido com estoque insuficiente");
    }

    [Fact]
    public async Task CancelarPedidoConfirmado_DeveRestaurarEstoque()
    {
        var clienteId = await CriarClienteAsync();
        var produtoId = await CriarProdutoAsync(estoque: 10);

        var pedidoId = await CriarPedidoAsync(
            clienteId, produtoId, quantidade: 3);

        // Confirma o pedido: estoque deve passar de 10 para 7.
        var confirmacao = await _client.PatchAsync(
            $"/api/pedidos/{pedidoId}/confirmar", null);

        Assert.Equal(
            HttpStatusCode.NoContent,
            confirmacao.StatusCode);

        var produtoAposConfirmacao = await _client.GetFromJsonAsync<ProdutoResponse>(
            $"/api/produtos/{produtoId}");

        Assert.NotNull(produtoAposConfirmacao);
        Assert.Equal(7, produtoAposConfirmacao.Estoque);

        // Cancela o pedido: estoque deve voltar para 10.
        var cancelamento = await _client.PatchAsync(
            $"/api/pedidos/{pedidoId}/cancelar", null);

        Assert.Equal(
            HttpStatusCode.NoContent,
            cancelamento.StatusCode);

        var produtoAposCancelamento = await _client.GetFromJsonAsync<ProdutoResponse>(
            $"/api/produtos/{produtoId}");

        Assert.NotNull(produtoAposCancelamento);
        Assert.Equal(10, produtoAposCancelamento.Estoque);
    }

    private sealed class IdResponse
    {
        public Guid Id { get; set; }
    }

    private sealed class ProdutoResponse
    {
        public int Estoque { get; set; }
    }

    private static HttpRequestMessage CriarRequisicaoComIdempotencia(
        object dados,
        string chave)
    {
        var requisicao = new HttpRequestMessage(HttpMethod.Post, "/api/pedidos")
        {
            Content = JsonContent.Create(dados)
        };

        requisicao.Headers.TryAddWithoutValidation(
            CabecalhosIdempotencia.IdempotencyKey,
            chave);

        return requisicao;
    }

    private static async Task ValidarRespostaAsync(
    HttpResponseMessage response,
    HttpStatusCode statusEsperado,
    string operacao)
    {
        var conteudo = await response.Content.ReadAsStringAsync();

        Assert.True(
            response.StatusCode == statusEsperado,
            $"{operacao}: esperado HTTP {(int)statusEsperado}, " +
            $"recebido HTTP {(int)response.StatusCode}. " +
            $"Resposta: {conteudo}");
    }
}
