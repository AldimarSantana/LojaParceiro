using ApiLojaParceiros.Dominio.Entidades;

namespace ApiLojaParceiros.Aplicacao.Contratos.Persistencia;

public interface IRepositorioIdempotencia
{
    Task<RegistroIdempotencia?> ObterPorOperacaoEChaveAsync(
        string operacao,
        string chave,
        CancellationToken cancellationToken = default);

    void Adicionar(RegistroIdempotencia registro);
}
