
using ApiLojaParceiros.Dominio.Entidades;

namespace ApiLojaParceiros.Dominio.Fabricas;

public class FabricaPedidoPadrao : FabricaPedido
{
    protected override Pedido CriarInstancia(Guid clienteId)
    {
        return new Pedido(clienteId);
    }
}
