using ApiLojaParceiros.Aplicacao.Contratos.Persistencia;
using ApiLojaParceiros.Aplicacao.DTOs.Clientes;

namespace ApiLojaParceiros.Aplicacao.Features.Clientes.Consultas;

public class ObterClientePorIdHandler
{
    private readonly IRepositorioCliente _repositorio;

    public ObterClientePorIdHandler(IRepositorioCliente repositorio)
    {
        _repositorio = repositorio;
    }

    public async Task<ClienteDTO?> Handle(
        ObterClientePorIdQuery query,
        CancellationToken cancellationToken = default)
    {
        var cliente = await _repositorio.ObterPorIdAsync(
            query.Id, cancellationToken);

        if (cliente is null)
            return null;

        return new ClienteDTO(
            cliente.Id,
            cliente.Nome,
            cliente.Email,
            cliente.CPF,
            cliente.Telefone,
            cliente.DataCadastro,
            cliente.Ativo);
    }
}