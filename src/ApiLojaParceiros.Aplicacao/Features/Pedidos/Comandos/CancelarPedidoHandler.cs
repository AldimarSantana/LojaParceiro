using ApiLojaParceiros.Aplicacao.Contratos.Persistencia;
using ApiLojaParceiros.Dominio.Entidades;
using ApiLojaParceiros.Dominio.Enumeradores;

namespace ApiLojaParceiros.Aplicacao.Features.Pedidos.Comandos;

public class CancelarPedidoHandler
{
    private readonly IRepositorioPedido _pedidos;
    private readonly IRepositorioProduto _produtos;
    private readonly IUnidadeDeTrabalho _unidadeDeTrabalho;

    public CancelarPedidoHandler(
        IRepositorioPedido pedidos,
        IRepositorioProduto produtos,
        IUnidadeDeTrabalho unidadeDeTrabalho)
    {
        _pedidos = pedidos;
        _produtos = produtos;
        _unidadeDeTrabalho = unidadeDeTrabalho;
    }

    public async Task Handle(
        CancelarPedidoCommand command,
        CancellationToken cancellationToken = default)
    {
        var pedido = await _pedidos.ObterPorIdComItensAsync(
            command.Id, cancellationToken);

        if (pedido is null)
            throw new KeyNotFoundException("Pedido não encontrado.");

        var produtosParaRepor = new List<(Produto Produto, int Quantidade)>();

        if (pedido.Status == StatusPedido.Confirmado)
        {
            foreach (var item in pedido.Itens.GroupBy(x => x.ProdutoId))
            {
                var produto = await _produtos.ObterPorIdAsync(
                    item.Key, cancellationToken);

                if (produto is null)
                    throw new KeyNotFoundException(
                        $"Produto {item.Key} não encontrado ao cancelar o pedido.");

                produtosParaRepor.Add((
                    produto,
                    item.Sum(x => x.Quantidade)));
            }
        }

        pedido.Cancelar();

        foreach (var item in produtosParaRepor)
        {
            item.Produto.ReporEstoque(item.Quantidade);
            _produtos.Atualizar(item.Produto);
        }

        _pedidos.Atualizar(pedido);

        await _unidadeDeTrabalho.SalvarAlteracoesAsync(cancellationToken);
    }
}