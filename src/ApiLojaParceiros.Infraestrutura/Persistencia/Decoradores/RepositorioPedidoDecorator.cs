
using ApiLojaParceiros.Aplicacao.Contratos.Persistencia;
using ApiLojaParceiros.Dominio.Entidades;
using Microsoft.Extensions.Logging;

namespace ApiLojaParceiros.Infraestrutura.Persistencia.Decoradores;

public class RepositorioPedidoDecorator
    : RepositorioDecorator<Pedido>, IRepositorioPedido
{
    private readonly IRepositorioPedido _repositorio;

    public RepositorioPedidoDecorator(
        IRepositorioPedido repositorio,
        ILogger<RepositorioPedidoDecorator> logger)
        : base(repositorio, logger)
    {
        _repositorio = repositorio;
    }

    public Task<Pedido?> ObterPorIdComItensAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return ExecutarAsync(
            nameof(ObterPorIdComItensAsync),
            () => _repositorio.ObterPorIdComItensAsync(
                id, cancellationToken));
    }
}
