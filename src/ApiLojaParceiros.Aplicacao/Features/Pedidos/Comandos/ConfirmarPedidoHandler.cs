
using ApiLojaParceiros.Aplicacao.Contratos.Persistencia;
using ApiLojaParceiros.Dominio.Entidades;
using ApiLojaParceiros.Dominio.Excecoes;

namespace ApiLojaParceiros.Aplicacao.Features.Pedidos.Comandos;

public class ConfirmarPedidoHandler
{
    private readonly IRepositorioPedido _pedidos;
    private readonly IRepositorioProduto _produtos;
    private readonly IUnidadeDeTrabalho _unidadeDeTrabalho;

    public ConfirmarPedidoHandler(
        IRepositorioPedido pedidos,
        IRepositorioProduto produtos,
        IUnidadeDeTrabalho unidadeDeTrabalho)
    {
        _pedidos = pedidos;
        _produtos = produtos;
        _unidadeDeTrabalho = unidadeDeTrabalho;
    }

    public async Task Handle(
        ConfirmarPedidoCommand command,
        CancellationToken cancellationToken = default)
    {
        var pedido = await _pedidos.ObterPorIdComItensAsync(
            command.Id,
            cancellationToken);

        if (pedido is null)
            throw new KeyNotFoundException("Pedido não encontrado.");

        var produtosPedido = new Dictionary<Guid, Produto>();

        // Primeiro valida todos os produtos e estoques.
        foreach (var item in pedido.Itens)
        {
            var produto = await _produtos.ObterPorIdAsync(
                item.ProdutoId,
                cancellationToken);

            if (produto is null)
                throw new KeyNotFoundException(
                    $"Produto {item.ProdutoId} não encontrado.");

            if (!produto.Ativo)
                throw new ConflitoOperacaoException(
                    $"O produto {produto.Nome} está inativo.");

            if (produto.Estoque < item.Quantidade)
                throw new ConflitoOperacaoException(
                    $"Estoque insuficiente para o produto {produto.Nome}.");

            produtosPedido.Add(produto.Id, produto);
        }

        // Valida a transição de status do pedido.
        pedido.Confirmar();

        // Realiza a baixa do estoque.
        foreach (var item in pedido.Itens)
        {
            var produto = produtosPedido[item.ProdutoId];

            produto.BaixarEstoque(item.Quantidade);

            _produtos.Atualizar(produto);
        }

        _pedidos.Atualizar(pedido);

        // Persiste todas as alterações em uma única operação.
        await _unidadeDeTrabalho.SalvarAlteracoesAsync(
            cancellationToken);
    }
}
