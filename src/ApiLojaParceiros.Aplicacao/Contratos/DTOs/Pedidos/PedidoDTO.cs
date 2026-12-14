namespace ApiLojaParceiros.Aplicacao.DTOs.Pedidos;

public record PedidoDTO(
    Guid Id,
    Guid ClienteId,
    DateTime DataPedido,
    decimal ValorTotal,
    string Status,
    IReadOnlyList<ItemPedidoRetornoDTO> Itens
);

public record ItemPedidoRetornoDTO(
    Guid ProdutoId,
    int Quantidade,
    decimal PrecoUnitario,
    decimal Subtotal
);