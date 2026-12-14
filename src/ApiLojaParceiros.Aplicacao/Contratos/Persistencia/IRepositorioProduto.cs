using ApiLojaParceiros.Dominio.Entidades;

namespace ApiLojaParceiros.Aplicacao.Contratos.Persistencia;

public interface IRepositorioProduto : IRepositorio<Produto>
{
    Task<IReadOnlyList<Produto>> BuscarPorNomeAsync(
        string nome,
        CancellationToken cancellationToken = default);
}