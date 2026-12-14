namespace ApiLojaParceiros.Aplicacao.Contratos.Persistencia;

public interface IRepositorio<T> where T : class
{
    Task<T?> ObterPorIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<T>> ObterTodosAsync(
        CancellationToken cancellationToken = default);

    Task<int> ContarAsync(
        CancellationToken cancellationToken = default);

    void Adicionar(T entidade);

    void Atualizar(T entidade);

    void Remover(T entidade);
}