using ApiLojaParceiros.Aplicacao.Contratos.Persistencia;

namespace ApiLojaParceiros.Aplicacao.Features.Produtos.Consultas;

public class ContarProdutosHandler
{
    private readonly IRepositorioProduto _repositorio;

    public ContarProdutosHandler(IRepositorioProduto repositorio)
    {
        _repositorio = repositorio;
    }

    public Task<int> Handle(
        ContarProdutosQuery query,
        CancellationToken cancellationToken = default)
    {
        return _repositorio.ContarAsync(cancellationToken);
    }
}