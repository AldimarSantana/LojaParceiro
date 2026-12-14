using ApiLojaParceiros.Dominio.Entidades;

namespace ApiLojaParceiros.Aplicacao.Contratos.Persistencia;

public interface IRepositorioPedido : IRepositorio<Pedido>
{
    Task<Pedido?> ObterPorIdComItensAsync(
        Guid id,
        CancellationToken cancellationToken = default);
}