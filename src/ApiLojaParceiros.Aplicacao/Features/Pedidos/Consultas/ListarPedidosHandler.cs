using ApiLojaParceiros.Aplicacao.Contratos.Persistencia;
using ApiLojaParceiros.Aplicacao.DTOs.Pedidos;

namespace ApiLojaParceiros.Aplicacao.Features.Pedidos.Consultas;

public class ListarPedidosHandler
{
    private readonly IRepositorioPedido _pedidos;

    public ListarPedidosHandler(IRepositorioPedido pedidos)
    {
        _pedidos = pedidos;
    }

    public async Task<IReadOnlyList<PedidoDTO>> Handle(
        ListarPedidosQuery query,
        CancellationToken cancellationToken = default)
    {
        var pedidos = await _pedidos.ObterTodosAsync(cancellationToken);

        var resultado = new List<PedidoDTO>();

        foreach (var pedido in pedidos)
        {
            var pedidoCompleto = await _pedidos.ObterPorIdComItensAsync(
                pedido.Id, cancellationToken);

            if (pedidoCompleto is null)
                continue;

            resultado.Add(new PedidoDTO(
                pedidoCompleto.Id,
                pedidoCompleto.ClienteId,
                pedidoCompleto.DataPedido,
                pedidoCompleto.ValorTotal,
                pedidoCompleto.Status.ToString(),
                pedidoCompleto.Itens.Select(item => new ItemPedidoRetornoDTO(
                    item.ProdutoId,
                    item.Quantidade,
                    item.PrecoUnitario,
                    item.Subtotal)).ToList()));
        }

        return resultado;
    }
}