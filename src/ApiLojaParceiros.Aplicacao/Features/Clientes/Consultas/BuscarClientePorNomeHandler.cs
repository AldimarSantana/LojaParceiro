using ApiLojaParceiros.Aplicacao.Contratos.Persistencia;
using ApiLojaParceiros.Aplicacao.DTOs.Clientes;

namespace ApiLojaParceiros.Aplicacao.Features.Clientes.Consultas;

public class BuscarClientePorNomeHandler
{
    private readonly IRepositorioCliente _repositorio;

    public BuscarClientePorNomeHandler(IRepositorioCliente repositorio)
    {
        _repositorio = repositorio;
    }

    public async Task<IReadOnlyList<ClienteDTO>> Handle(
        BuscarClientePorNomeQuery query,
        CancellationToken cancellationToken = default)
    {
        var clientes = await _repositorio.BuscarPorNomeAsync(
            query.Nome, cancellationToken);

        return clientes.Select(cliente => new ClienteDTO(
            cliente.Id,
            cliente.Nome,
            cliente.Email,
            cliente.CPF,
            cliente.Telefone,
            cliente.DataCadastro,
            cliente.Ativo)).ToList();
    }
}