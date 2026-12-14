using ApiLojaParceiros.Aplicacao.Contratos.Persistencia;
using ApiLojaParceiros.Dominio.Entidades;
using ApiLojaParceiros.Infraestrutura.Persistencia.Contexto;
using Microsoft.EntityFrameworkCore;

namespace ApiLojaParceiros.Infraestrutura.Persistencia.Repositorios;

public class RepositorioProduto
    : RepositorioBase<Produto>, IRepositorioProduto
{
    public RepositorioProduto(LojaDbContext contexto)
        : base(contexto)
    {
    }

    public async Task<IReadOnlyList<Produto>> BuscarPorNomeAsync(
        string nome,
        CancellationToken cancellationToken = default)
    {
        return await DbSet
            .AsNoTracking()
            .Where(p => p.Nome.Contains(nome))
            .ToListAsync(cancellationToken);
    }
}