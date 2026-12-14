using ApiLojaParceiros.Aplicacao.Contratos.Persistencia;

namespace ApiLojaParceiros.Aplicacao.Features.Produtos.Comandos;

public class AtualizarProdutoHandler
{
    private readonly IRepositorioProduto _repositorio;
    private readonly IUnidadeDeTrabalho _unidadeDeTrabalho;

    public AtualizarProdutoHandler(
        IRepositorioProduto repositorio,
        IUnidadeDeTrabalho unidadeDeTrabalho)
    {
        _repositorio = repositorio;
        _unidadeDeTrabalho = unidadeDeTrabalho; 
    }

    public async Task Handle(
        AtualizarProdutoCommand command,
        CancellationToken cancellationToken = default)
    {
        var produto = await _repositorio.ObterPorIdAsync(
            command.Id, cancellationToken);

        if (produto is null)
            throw new KeyNotFoundException("Produto não encontrado.");

        var dados = command.Dados;

        produto.AtualizarDados(
            dados.Nome,
            dados.Descricao,
            dados.Preco);

        _repositorio.Atualizar(produto);

        await _unidadeDeTrabalho.SalvarAlteracoesAsync(cancellationToken);
    }
}