using ApiLojaParceiros.Aplicacao.Contratos.Persistencia;

namespace ApiLojaParceiros.Aplicacao.Features.Clientes.Consultas;

public class ContarClientesHandler
{
    private readonly IRepositorioCliente _repositorio;

    public ContarClientesHandler(IRepositorioCliente repositorio)
    {
        _repositorio = repositorio;
    }

    public Task<int> Handle(
        ContarClientesQuery query,
        CancellationToken cancellationToken = default)
    {
        return _repositorio.ContarAsync(cancellationToken);
    }
}