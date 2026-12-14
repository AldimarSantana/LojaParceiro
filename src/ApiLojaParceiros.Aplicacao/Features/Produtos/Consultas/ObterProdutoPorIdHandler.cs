using ApiLojaParceiros.Aplicacao.Contratos.Persistencia;
using ApiLojaParceiros.Aplicacao.DTOs.Produtos;

namespace ApiLojaParceiros.Aplicacao.Features.Produtos.Consultas;

public class ObterProdutoPorIdHandler
{
    private readonly IRepositorioProduto _repositorio;

    public ObterProdutoPorIdHandler(IRepositorioProduto repositorio)
    {
        _repositorio = repositorio;
    }

    public async Task<ProdutoDTO?> Handle(
        ObterProdutoPorIdQuery query,
        CancellationToken cancellationToken = default)
    {
        var produto = await _repositorio.ObterPorIdAsync(
            query.Id, cancellationToken);

        if (produto is null)
            return null;

        return new ProdutoDTO(
            produto.Id,
            produto.Nome,
            produto.Descricao,
            produto.Preco,
            produto.Estoque,
            produto.Ativo,
            produto.DataCadastro);
    }
}