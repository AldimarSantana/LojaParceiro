using ApiLojaParceiros.Aplicacao.Contratos.Persistencia;

namespace ApiLojaParceiros.Aplicacao.Features.Clientes.Comandos;

public class DesativarClienteHandler
{
    private readonly IRepositorioCliente _repositorio;
    private readonly IUnidadeDeTrabalho _unidadeDeTrabalho;

    public DesativarClienteHandler(
        IRepositorioCliente repositorio,
        IUnidadeDeTrabalho unidadeDeTrabalho)
    {
        _repositorio = repositorio;
        _unidadeDeTrabalho = unidadeDeTrabalho;
    }

    public async Task Handle(
        DesativarClienteCommand command,
        CancellationToken cancellationToken = default)
    {
        var cliente = await _repositorio.ObterPorIdAsync(
            command.Id, cancellationToken);

        if (cliente is null)
            throw new KeyNotFoundException("Cliente não encontrado.");

        cliente.Desativar();

        _repositorio.Atualizar(cliente);

        await _unidadeDeTrabalho.SalvarAlteracoesAsync(cancellationToken);
    }
}