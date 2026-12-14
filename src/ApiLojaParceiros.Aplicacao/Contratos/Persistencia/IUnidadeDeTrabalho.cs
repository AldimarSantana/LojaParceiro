namespace ApiLojaParceiros.Aplicacao.Contratos.Persistencia;

public interface IUnidadeDeTrabalho
{
    Task<int> SalvarAlteracoesAsync(
        CancellationToken cancellationToken = default);
}
