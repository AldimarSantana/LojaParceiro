namespace ApiLojaParceiros.Aplicacao.Contratos.Idempotencia;

public interface IServicoIdempotencia
{
    Task<TResult?> TentarObterResultadoAsync<TResult>(
        string operacao,
        string? chave,
        object payload,
        CancellationToken cancellationToken = default);

    void Registrar<TResult>(
        string operacao,
        string? chave,
        object payload,
        TResult resultado);
}
