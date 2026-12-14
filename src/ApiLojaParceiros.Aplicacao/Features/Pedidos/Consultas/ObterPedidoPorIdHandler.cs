using ApiLojaParceiros.Aplicacao.Contratos.Persistencia;
using ApiLojaParceiros.Aplicacao.DTOs.Pedidos;

namespace ApiLojaParceiros.Aplicacao.Features.Pedidos.Consultas;

public class ObterPedidoPorIdHandler
{
    private readonly IRepositorioPedido _pedidos;

    public ObterPedidoPorIdHandler(IRepositorioPedido pedidos)
    {
        _pedidos = pedidos;
    }

    public async Task<PedidoDTO?> Handle(
        ObterPedidoPorIdQuery query,
        CancellationToken cancellationToken = default)
    {
        var pedido = await _pedidos.ObterPorIdComItensAsync(
            query.Id, cancellationToken);

        if (pedido is null)
            return null;

        return new PedidoDTO(
            pedido.Id,
            pedido.ClienteId,
            pedido.DataPedido,
            pedido.ValorTotal,
            pedido.Status.ToString(),
            pedido.Itens.Select(item => new ItemPedidoRetornoDTO(
                item.ProdutoId,
                item.Quantidade,
                item.PrecoUnitario,
                item.Subtotal)).ToList());
    }
}