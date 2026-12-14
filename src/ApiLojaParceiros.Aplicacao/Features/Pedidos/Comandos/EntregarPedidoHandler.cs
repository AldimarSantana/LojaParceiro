using ApiLojaParceiros.Aplicacao.Contratos.Persistencia;

namespace ApiLojaParceiros.Aplicacao.Features.Pedidos.Comandos;

public class EntregarPedidoHandler
{
    private readonly IRepositorioPedido _pedidos;
    private readonly IUnidadeDeTrabalho _unidadeDeTrabalho;

    public EntregarPedidoHandler(
        IRepositorioPedido pedidos,
        IUnidadeDeTrabalho unidadeDeTrabalho)
    {
        _pedidos = pedidos;
        _unidadeDeTrabalho = unidadeDeTrabalho;
    }

    public async Task Handle(
        EntregarPedidoCommand command,
        CancellationToken cancellationToken = default)
    {
        var pedido = await _pedidos.ObterPorIdAsync(
            command.Id, cancellationToken);

        if (pedido is null)
            throw new KeyNotFoundException("Pedido não encontrado.");

        pedido.Entregar();

        _pedidos.Atualizar(pedido);

        await _unidadeDeTrabalho.SalvarAlteracoesAsync(cancellationToken);
    }
}