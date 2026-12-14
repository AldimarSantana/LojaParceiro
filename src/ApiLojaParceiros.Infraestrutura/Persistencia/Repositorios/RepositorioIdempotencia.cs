using ApiLojaParceiros.Aplicacao.Contratos.Persistencia;
using ApiLojaParceiros.Dominio.Entidades;
using ApiLojaParceiros.Infraestrutura.Persistencia.Contexto;
using Microsoft.EntityFrameworkCore;

namespace ApiLojaParceiros.Infraestrutura.Persistencia.Repositorios;

public class RepositorioIdempotencia : IRepositorioIdempotencia
{
    private readonly LojaDbContext _contexto;

    public RepositorioIdempotencia(LojaDbContext contexto)
    {
        _contexto = contexto;
    }

    public async Task<RegistroIdempotencia?> ObterPorOperacaoEChaveAsync(
        string operacao,
        string chave,
        CancellationToken cancellationToken = default)
    {
        return await _contexto.RegistrosIdempotencia
            .FirstOrDefaultAsync(
                r => r.Operacao == operacao && r.Chave == chave,
                cancellationToken);
    }

    public void Adicionar(RegistroIdempotencia registro)
    {
        _contexto.RegistrosIdempotencia.Add(registro);
    }
}
