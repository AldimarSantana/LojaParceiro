using ApiLojaParceiros.Aplicacao.Contratos.Persistencia;
using ApiLojaParceiros.Aplicacao.DTOs.Produtos;

namespace ApiLojaParceiros.Aplicacao.Features.Produtos.Consultas;

public class ListarProdutosHandler
{
    private readonly IRepositorioProduto _repositorio;

    public ListarProdutosHandler(IRepositorioProduto repositorio)
    {
        _repositorio = repositorio;
    }

    public async Task<IReadOnlyList<ProdutoDTO>> Handle(
        ListarProdutosQuery query,
        CancellationToken cancellationToken = default)
    {
        var produtos = await _repositorio.ObterTodosAsync(cancellationToken);

        return produtos.Select(produto => new ProdutoDTO(
            produto.Id,
            produto.Nome,
            produto.Descricao,
            produto.Preco,
            produto.Estoque,
            produto.Ativo,
            produto.DataCadastro)).ToList();
    }
}