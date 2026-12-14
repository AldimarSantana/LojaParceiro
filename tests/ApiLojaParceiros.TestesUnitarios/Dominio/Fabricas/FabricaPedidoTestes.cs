
using ApiLojaParceiros.Dominio.Entidades;
using ApiLojaParceiros.Dominio.Enumeradores;
using ApiLojaParceiros.Dominio.Excecoes;
using ApiLojaParceiros.Dominio.Fabricas;

namespace ApiLojaParceiros.TestesUnitarios.Dominio.Fabricas;

public class FabricaPedidoTestes
{
    private readonly FabricaPedidoPadrao _fabrica = new();

    [Fact]
    public void Criar_DadosValidos_DeveCriarPedidoComItens()
    {
        var clienteId = Guid.NewGuid();
        var produto = new Produto("Notebook", "Descrição", 3500m, 10);

        var itens = new List<(Produto Produto, int Quantidade)>
        {
            (produto, 2)
        };

        var pedido = _fabrica.Criar(clienteId, itens);

        Assert.NotNull(pedido);
        Assert.Equal(clienteId, pedido.ClienteId);
        Assert.Single(pedido.Itens);
        Assert.Equal(StatusPedido.Pendente, pedido.Status);
    }

    [Fact]
    public void Criar_ListaDeItensNula_DeveLancarExcecao()
    {
        Assert.Throws<ArgumentNullException>(
            () => _fabrica.Criar(
                Guid.NewGuid(),
                null!));
    }

    [Fact]
    public void Criar_ListaDeItensVazia_DeveLancarExcecao()
    {
        Assert.Throws<ArgumentException>(
            () => _fabrica.Criar(
                Guid.NewGuid(),
                Enumerable.Empty<(Produto, int)>()));
    }

    [Fact]
    public void Criar_ClienteIdVazio_DeveLancarExcecao()
    {
        var produto = new Produto("Notebook", "Descrição", 3500m, 10);

        var itens = new List<(Produto Produto, int Quantidade)>
        {
            (produto, 1)
        };

        Assert.Throws<ArgumentException>(
            () => _fabrica.Criar(Guid.Empty, itens));
    }

    [Fact]
    public void Criar_ProdutoComEstoqueInsuficiente_DeveLancarExcecao()
    {
        var produto = new Produto("Notebook", "Descrição", 3500m, 1);

        var itens = new List<(Produto Produto, int Quantidade)>
        {
            (produto, 2)
        };

        Assert.Throws<ConflitoOperacaoException>(
            () => _fabrica.Criar(Guid.NewGuid(), itens));
    }

    [Fact]
    public void Criar_ProdutoInativo_DeveLancarExcecao()
    {
        var produto = new Produto("Notebook", "Descrição", 3500m, 10);
        produto.Desativar();

        var itens = new List<(Produto Produto, int Quantidade)>
        {
            (produto, 1)
        };

        Assert.Throws<ConflitoOperacaoException>(
            () => _fabrica.Criar(Guid.NewGuid(), itens));
    }
}
