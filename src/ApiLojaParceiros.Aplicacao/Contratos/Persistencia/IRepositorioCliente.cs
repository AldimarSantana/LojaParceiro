using ApiLojaParceiros.Dominio.Entidades;

namespace ApiLojaParceiros.Aplicacao.Contratos.Persistencia;

public interface IRepositorioCliente : IRepositorio<Cliente>
{
    Task<IReadOnlyList<Cliente>> BuscarPorNomeAsync(
        string nome,
        CancellationToken cancellationToken = default);
}