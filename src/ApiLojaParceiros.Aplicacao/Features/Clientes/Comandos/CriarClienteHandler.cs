using ApiLojaParceiros.Aplicacao.Contratos.Idempotencia;
using ApiLojaParceiros.Aplicacao.Contratos.Persistencia;
using ApiLojaParceiros.Aplicacao.DTOs.Clientes;
using ApiLojaParceiros.Aplicacao.Idempotencia;
using ApiLojaParceiros.Dominio.Entidades;

namespace ApiLojaParceiros.Aplicacao.Features.Clientes.Comandos;

public class CriarClienteHandler
{
    private readonly IRepositorioCliente _repositorio;
    private readonly IUnidadeDeTrabalho _unidadeDeTrabalho;
    private readonly IServicoIdempotencia _idempotencia;

    public CriarClienteHandler(
        IRepositorioCliente repositorio,
        IUnidadeDeTrabalho unidadeDeTrabalho,
        IServicoIdempotencia idempotencia)
    {
        _repositorio = repositorio;
        _unidadeDeTrabalho = unidadeDeTrabalho;
        _idempotencia = idempotencia;
    }

    public async Task<ClienteDTO> Handle(
        CriarClienteCommand command,
        CancellationToken cancellationToken = default)
    {
        var resultadoExistente = await _idempotencia.TentarObterResultadoAsync<ClienteDTO>(
            OperacoesIdempotencia.CriarCliente,
            command.ChaveIdempotencia,
            command.Dados,
            cancellationToken);

        if (resultadoExistente is not null)
            return resultadoExistente;

        var dados = command.Dados;

        var cliente = new Cliente(
            dados.Nome,
            dados.Email,
            dados.CPF,
            dados.Telefone);

        _repositorio.Adicionar(cliente);

        var resultado = new ClienteDTO(
            cliente.Id,
            cliente.Nome,
            cliente.Email,
            cliente.CPF,
            cliente.Telefone,
            cliente.DataCadastro,
            cliente.Ativo);

        _idempotencia.Registrar(
            OperacoesIdempotencia.CriarCliente,
            command.ChaveIdempotencia,
            command.Dados,
            resultado);

        await _unidadeDeTrabalho.SalvarAlteracoesAsync(cancellationToken);

        return resultado;
    }
}
