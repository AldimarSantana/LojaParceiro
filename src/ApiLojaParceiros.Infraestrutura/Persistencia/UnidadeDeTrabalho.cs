using ApiLojaParceiros.Aplicacao.Contratos.Persistencia;
using ApiLojaParceiros.Infraestrutura.Persistencia.Contexto;

namespace ApiLojaParceiros.Infraestrutura.Persistencia;

public class UnidadeDeTrabalho : IUnidadeDeTrabalho
{
    private readonly LojaDbContext _context;

    public UnidadeDeTrabalho(LojaDbContext context)
    {
        _context = context;
    }

    public async Task<int> SalvarAlteracoesAsync(
        CancellationToken cancellationToken = default)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }
}