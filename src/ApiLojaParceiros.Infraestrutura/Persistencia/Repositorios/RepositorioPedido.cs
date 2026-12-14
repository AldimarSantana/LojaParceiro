using ApiLojaParceiros.Aplicacao.Contratos.Persistencia;
using ApiLojaParceiros.Dominio.Entidades;
using ApiLojaParceiros.Infraestrutura.Persistencia.Contexto;
using Microsoft.EntityFrameworkCore;

namespace ApiLojaParceiros.Infraestrutura.Persistencia.Repositorios;

public class RepositorioPedido
    : RepositorioBase<Pedido>, IRepositorioPedido
{
    public RepositorioPedido(LojaDbContext contexto)
        : base(contexto)
    {
    }

    public async Task<Pedido?> ObterPorIdComItensAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(p => p.Itens)
            .FirstOrDefaultAsync(
                p => p.Id == id,
                cancellationToken);
    }
}