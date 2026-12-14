using ApiLojaParceiros.Aplicacao.Contratos.Persistencia;
using ApiLojaParceiros.Dominio.Entidades;
using ApiLojaParceiros.Infraestrutura.Persistencia.Contexto;
using Microsoft.EntityFrameworkCore;

namespace ApiLojaParceiros.Infraestrutura.Persistencia.Repositorios;

public class RepositorioCliente
    : RepositorioBase<Cliente>, IRepositorioCliente
{
    public RepositorioCliente(LojaDbContext contexto)
        : base(contexto)
    {
    }

    public async Task<IReadOnlyList<Cliente>> BuscarPorNomeAsync(
        string nome,
        CancellationToken cancellationToken = default)
    {
        return await DbSet
            .AsNoTracking()
            .Where(c => c.Nome.Contains(nome))
            .ToListAsync(cancellationToken);
    }
}