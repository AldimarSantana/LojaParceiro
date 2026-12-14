using ApiLojaParceiros.Aplicacao.Contratos.Idempotencia;
using ApiLojaParceiros.Aplicacao.Contratos.Persistencia;
using ApiLojaParceiros.Aplicacao.DTOs.Produtos;
using ApiLojaParceiros.Aplicacao.Idempotencia;
using ApiLojaParceiros.Dominio.Entidades;

namespace ApiLojaParceiros.Aplicacao.Features.Produtos.Comandos;

public class CriarProdutoHandler
{
    private readonly IRepositorioProduto _repositorio;
    private readonly IUnidadeDeTrabalho _unidadeDeTrabalho;
    private readonly IServicoIdempotencia _idempotencia;

    public CriarProdutoHandler(
        IRepositorioProduto repositorio,
        IUnidadeDeTrabalho unidadeDeTrabalho,
        IServicoIdempotencia idempotencia)
    {
        _repositorio = repositorio;
        _unidadeDeTrabalho = unidadeDeTrabalho;
        _idempotencia = idempotencia;
    }

    public async Task<ProdutoDTO> Handle(
        CriarProdutoCommand command,
        CancellationToken cancellationToken = default)
    {
        var resultadoExistente = await _idempotencia.TentarObterResultadoAsync<ProdutoDTO>(
            OperacoesIdempotencia.CriarProduto,
            command.ChaveIdempotencia,
            command.Dados,
            cancellationToken);

        if (resultadoExistente is not null)
            return resultadoExistente;

        var dados = command.Dados;

        var produto = new Produto(
            dados.Nome,
            dados.Descricao,
            dados.Preco,
            dados.Estoque);

        _repositorio.Adicionar(produto);

        var resultado = new ProdutoDTO(
            produto.Id,
            produto.Nome,
            produto.Descricao,
            produto.Preco,
            produto.Estoque,
            produto.Ativo,
            produto.DataCadastro);

        _idempotencia.Registrar(
            OperacoesIdempotencia.CriarProduto,
            command.ChaveIdempotencia,
            command.Dados,
            resultado);

        await _unidadeDeTrabalho.SalvarAlteracoesAsync(cancellationToken);

        return resultado;
    }
}
