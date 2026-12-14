using ApiLojaParceiros.Aplicacao.Contratos.Persistencia;
using ApiLojaParceiros.Infraestrutura.Persistencia.Contexto;
using Microsoft.EntityFrameworkCore;

namespace ApiLojaParceiros.Infraestrutura.Persistencia.Repositorios;

public class RepositorioBase<T> : IRepositorio<T> where T : class
{
    protected readonly LojaDbContext Contexto;
    protected readonly DbSet<T> DbSet;

    public RepositorioBase(LojaDbContext contexto)
    {
        Contexto = contexto;
        DbSet = contexto.Set<T>();
    }

    public async Task<T?> ObterPorIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return await DbSet.FindAsync(
            new object[] { id },
            cancellationToken);
    }

    public async Task<IReadOnlyList<T>> ObterTodosAsync(
        CancellationToken cancellationToken = default)
    {
        return await DbSet
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public async Task<int> ContarAsync(
        CancellationToken cancellationToken = default)
    {
        return await DbSet.CountAsync(cancellationToken);
    }

    public void Adicionar(T entidade)
    {
        DbSet.Add(entidade);
    }

    public void Atualizar(T entidade)
    {
        DbSet.Update(entidade);
    }

    public void Remover(T entidade)
    {
        DbSet.Remove(entidade);
    }
}