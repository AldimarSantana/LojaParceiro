
namespace ApiLojaParceiros.Dominio.Entidades;

public class ItemPedido
{
    public Guid Id { get; private set; }
    public Guid PedidoId { get; private set; }
    public Guid ProdutoId { get; private set; }
    public int Quantidade { get; private set; }
    public decimal PrecoUnitario { get; private set; }

    public decimal Subtotal => Quantidade * PrecoUnitario;

    private ItemPedido() { } 

    internal ItemPedido(
    Guid pedidoId,
    Guid produtoId,
    int quantidade,
    decimal precoUnitario)
    {
        if (pedidoId == Guid.Empty)
            throw new ArgumentException("O pedido é obrigatório.");

        if (produtoId == Guid.Empty)
            throw new ArgumentException("O produto é obrigatório.");

        if (quantidade <= 0)
            throw new ArgumentException(
                "A quantidade deve ser maior que zero.");

        if (precoUnitario <= 0)
            throw new ArgumentException(
                "O preço unitário deve ser maior que zero.");

        Id = Guid.NewGuid();
        PedidoId = pedidoId;
        ProdutoId = produtoId;
        Quantidade = quantidade;
        PrecoUnitario = precoUnitario;
    }
}
