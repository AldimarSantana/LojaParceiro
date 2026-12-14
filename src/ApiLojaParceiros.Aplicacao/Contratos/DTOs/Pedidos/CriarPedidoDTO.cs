using System.ComponentModel.DataAnnotations;

public record CriarPedidoDTO(
    [param: Required]
    Guid ClienteId,

    [param: Required]
    [param: MinLength(1, ErrorMessage = "O pedido precisa ter pelo menos um item.")]
    IReadOnlyList<ItemPedidoDTO> Itens
);

public record ItemPedidoDTO(
    [param: Required]
    Guid ProdutoId,

    [param: Range(1, int.MaxValue)]
    int Quantidade
);