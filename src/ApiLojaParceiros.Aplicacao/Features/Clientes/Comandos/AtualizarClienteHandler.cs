using ApiLojaParceiros.Aplicacao.Contratos.Persistencia;

namespace ApiLojaParceiros.Aplicacao.Features.Clientes.Comandos;

public class AtualizarClienteHandler
{
    private readonly IRepositorioCliente _repositorio;
    private readonly IUnidadeDeTrabalho _unidadeDeTrabalho;

    public AtualizarClienteHandler(
      IRepositorioCliente repositorio,
      IUnidadeDeTrabalho unidadeDeTrabalho)
    {
        _repositorio = repositorio;
        _unidadeDeTrabalho = unidadeDeTrabalho;
    }

    public async Task Handle(
        AtualizarClienteCommand command,
        CancellationToken cancellationToken = default)
    {
        var cliente = await _repositorio.ObterPorIdAsync(
            command.Id, cancellationToken);

        if (cliente is null)
            throw new KeyNotFoundException("Cliente não encontrado.");

        var dados = command.Dados;

        cliente.AtualizarDados(
            dados.Nome,
            dados.Email,
            dados.CPF,
            dados.Telefone);

        _repositorio.Atualizar(cliente);

        await _unidadeDeTrabalho.SalvarAlteracoesAsync(cancellationToken);
    }
}