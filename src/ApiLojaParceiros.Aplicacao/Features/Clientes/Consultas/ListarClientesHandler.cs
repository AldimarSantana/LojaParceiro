using ApiLojaParceiros.Aplicacao.Contratos.Persistencia;
using ApiLojaParceiros.Aplicacao.DTOs.Clientes;

namespace ApiLojaParceiros.Aplicacao.Features.Clientes.Consultas;

public class ListarClientesHandler
{
    private readonly IRepositorioCliente _repositorio;

    public ListarClientesHandler(IRepositorioCliente repositorio)
    {
        _repositorio = repositorio;
    }

    public async Task<IReadOnlyList<ClienteDTO>> Handle(
        ListarClientesQuery query,
        CancellationToken cancellationToken = default)
    {
        var clientes = await _repositorio.ObterTodosAsync(cancellationToken);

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