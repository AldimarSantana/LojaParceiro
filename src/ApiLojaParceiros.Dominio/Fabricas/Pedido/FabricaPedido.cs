
using ApiLojaParceiros.Dominio.Entidades;

namespace ApiLojaParceiros.Dominio.Fabricas;

public abstract class FabricaPedido
{
    public Pedido Criar(
        Guid clienteId,
        IEnumerable<(Produto Produto, int Quantidade)> itens)
    {
        ArgumentNullException.ThrowIfNull(itens);

        var itensLista = itens.ToList();

        if (itensLista.Count == 0)
            throw new ArgumentException(
                "O pedido precisa ter pelo menos um item.",
                nameof(itens));

        var pedido = CriarInstancia(clienteId);

        foreach (var item in itensLista)
        {
            pedido.AdicionarItem(item.Produto, item.Quantidade);
        }

        return pedido;
    }

    protected abstract Pedido CriarInstancia(Guid clienteId);
}
