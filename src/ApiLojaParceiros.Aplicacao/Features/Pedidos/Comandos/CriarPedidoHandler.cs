
using ApiLojaParceiros.Aplicacao.Contratos.Idempotencia;
using ApiLojaParceiros.Aplicacao.Contratos.Persistencia;
using ApiLojaParceiros.Aplicacao.DTOs.Pedidos;
using ApiLojaParceiros.Aplicacao.Idempotencia;
using ApiLojaParceiros.Dominio.Entidades;
using ApiLojaParceiros.Dominio.Fabricas;

namespace ApiLojaParceiros.Aplicacao.Features.Pedidos.Comandos;

public class CriarPedidoHandler
{
    private readonly IRepositorioCliente _clientes;
    private readonly IRepositorioProduto _produtos;
    private readonly IRepositorioPedido _pedidos;
    private readonly IUnidadeDeTrabalho _unidadeDeTrabalho;
    private readonly FabricaPedido _fabricaPedido;
    private readonly IServicoIdempotencia _idempotencia;

    public CriarPedidoHandler(
        IRepositorioCliente clientes,
        IRepositorioProduto produtos,
        IRepositorioPedido pedidos,
        IUnidadeDeTrabalho unidadeDeTrabalho,
        FabricaPedido fabricaPedido,
        IServicoIdempotencia idempotencia)
    {
        _clientes = clientes;
        _produtos = produtos;
        _pedidos = pedidos;
        _unidadeDeTrabalho = unidadeDeTrabalho;
        _fabricaPedido = fabricaPedido;
        _idempotencia = idempotencia;
    }

    public async Task<PedidoDTO> Handle(
        CriarPedidoCommand command,
        CancellationToken cancellationToken = default)
    {
        var resultadoExistente = await _idempotencia.TentarObterResultadoAsync<PedidoDTO>(
            OperacoesIdempotencia.CriarPedido,
            command.ChaveIdempotencia,
            command.Dados,
            cancellationToken);

        if (resultadoExistente is not null)
            return resultadoExistente;

        var dados = command.Dados;

        var cliente = await _clientes.ObterPorIdAsync(
            dados.ClienteId, cancellationToken);

        if (cliente is null || !cliente.Ativo)
            throw new KeyNotFoundException(
                "Cliente não encontrado ou inativo.");

        var itens = new List<(Produto Produto, int Quantidade)>();

        foreach (var item in dados.Itens)
        {
            var produto = await _produtos.ObterPorIdAsync(
                item.ProdutoId, cancellationToken);

            if (produto is null || !produto.Ativo)
                throw new KeyNotFoundException(
                    $"Produto {item.ProdutoId} não encontrado ou inativo.");

            itens.Add((produto, item.Quantidade));
        }

        var pedido = _fabricaPedido.Criar(cliente.Id, itens);

        _pedidos.Adicionar(pedido);

        var resultado = MapearPedido(pedido);

        _idempotencia.Registrar(
            OperacoesIdempotencia.CriarPedido,
            command.ChaveIdempotencia,
            command.Dados,
            resultado);

        await _unidadeDeTrabalho.SalvarAlteracoesAsync(cancellationToken);

        return resultado;
    }

    private static PedidoDTO MapearPedido(Pedido pedido)
    {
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
