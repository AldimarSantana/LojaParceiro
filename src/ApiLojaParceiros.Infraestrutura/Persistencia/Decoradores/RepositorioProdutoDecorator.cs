
using ApiLojaParceiros.Aplicacao.Contratos.Persistencia;
using ApiLojaParceiros.Dominio.Entidades;
using Microsoft.Extensions.Logging;

namespace ApiLojaParceiros.Infraestrutura.Persistencia.Decoradores;

public class RepositorioProdutoDecorator
    : RepositorioDecorator<Produto>, IRepositorioProduto
{
    private readonly IRepositorioProduto _repositorio;

    public RepositorioProdutoDecorator(
        IRepositorioProduto repositorio,
        ILogger<RepositorioProdutoDecorator> logger)
        : base(repositorio, logger)
    {
        _repositorio = repositorio;
    }

    public Task<IReadOnlyList<Produto>> BuscarPorNomeAsync(
        string nome,
        CancellationToken cancellationToken = default)
    {
        return ExecutarAsync(
            nameof(BuscarPorNomeAsync),
            () => _repositorio.BuscarPorNomeAsync(
                nome, cancellationToken));
    }
}
