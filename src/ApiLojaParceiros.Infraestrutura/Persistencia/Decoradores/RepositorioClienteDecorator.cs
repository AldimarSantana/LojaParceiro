
using ApiLojaParceiros.Aplicacao.Contratos.Persistencia;
using ApiLojaParceiros.Dominio.Entidades;
using Microsoft.Extensions.Logging;

namespace ApiLojaParceiros.Infraestrutura.Persistencia.Decoradores;

public class RepositorioClienteDecorator
    : RepositorioDecorator<Cliente>, IRepositorioCliente
{
    private readonly IRepositorioCliente _repositorio;

    public RepositorioClienteDecorator(
        IRepositorioCliente repositorio,
        ILogger<RepositorioClienteDecorator> logger)
        : base(repositorio, logger)
    {
        _repositorio = repositorio;
    }

    public Task<IReadOnlyList<Cliente>> BuscarPorNomeAsync(
        string nome,
        CancellationToken cancellationToken = default)
    {
        return ExecutarAsync(
            nameof(BuscarPorNomeAsync),
            () => _repositorio.BuscarPorNomeAsync(
                nome, cancellationToken));
    }
}
