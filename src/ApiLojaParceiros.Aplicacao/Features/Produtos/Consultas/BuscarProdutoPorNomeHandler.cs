using ApiLojaParceiros.Aplicacao.Contratos.Persistencia;
using ApiLojaParceiros.Aplicacao.DTOs.Produtos;

namespace ApiLojaParceiros.Aplicacao.Features.Produtos.Consultas;

public class BuscarProdutoPorNomeHandler
{
    private readonly IRepositorioProduto _repositorio;

    public BuscarProdutoPorNomeHandler(IRepositorioProduto repositorio)
    {
        _repositorio = repositorio;
    }

    public async Task<IReadOnlyList<ProdutoDTO>> Handle(
        BuscarProdutoPorNomeQuery query,
        CancellationToken cancellationToken = default)
    {
        var produtos = await _repositorio.BuscarPorNomeAsync(
            query.Nome, cancellationToken);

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