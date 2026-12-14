using ApiLojaParceiros.Aplicacao.Contratos.Persistencia;

namespace ApiLojaParceiros.Aplicacao.Features.Produtos.Comandos;

public class DesativarProdutoHandler
{
    private readonly IRepositorioProduto _repositorio;
    private readonly IUnidadeDeTrabalho _unidadeDeTrabalho;

    public DesativarProdutoHandler(
        IRepositorioProduto repositorio,
        IUnidadeDeTrabalho unidadeDeTrabalho)
    {
        _repositorio = repositorio;
        _unidadeDeTrabalho = unidadeDeTrabalho;
    }

    public async Task Handle(
        DesativarProdutoCommand command,
        CancellationToken cancellationToken = default)
    {
        var produto = await _repositorio.ObterPorIdAsync(
            command.Id, cancellationToken);

        if (produto is null)
            throw new KeyNotFoundException("Produto não encontrado.");

        produto.Desativar();

        _repositorio.Atualizar(produto);

        await _unidadeDeTrabalho.SalvarAlteracoesAsync(cancellationToken);
    }
}