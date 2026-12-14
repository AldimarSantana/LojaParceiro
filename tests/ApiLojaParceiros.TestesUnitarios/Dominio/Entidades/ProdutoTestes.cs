
using ApiLojaParceiros.Dominio.Entidades;
using ApiLojaParceiros.Dominio.Excecoes;

namespace ApiLojaParceiros.TestesUnitarios.Dominio.Entidades;

public class ProdutoTestes
{
    [Fact]
    public void Construtor_DadosValidos_DeveCriarProduto()
    {
        var produto = new Produto(" Notebook ", "Descrição", 3500m, 10);

        Assert.NotEqual(Guid.Empty, produto.Id);
        Assert.Equal("Notebook", produto.Nome);
        Assert.Equal("Descrição", produto.Descricao);
        Assert.Equal(3500m, produto.Preco);
        Assert.Equal(10, produto.Estoque);
        Assert.True(produto.Ativo);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public void Construtor_NomeInvalido_DeveLancarExcecao(string? nome)
    {
        Assert.Throws<ArgumentException>(
            () => new Produto(nome!, "Descrição", 100m, 10));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-10)]
    public void Construtor_PrecoInvalido_DeveLancarExcecao(decimal preco)
    {
        Assert.Throws<ArgumentException>(
            () => new Produto("Produto", "Descrição", preco, 10));
    }

    [Fact]
    public void Construtor_EstoqueNegativo_DeveLancarExcecao()
    {
        Assert.Throws<ArgumentException>(
            () => new Produto("Produto", "Descrição", 100m, -1));
    }

    [Fact]
    public void BaixarEstoque_QuantidadeValida_DeveAtualizarEstoque()
    {
        var produto = new Produto("Produto", "Descrição", 100m, 10);

        produto.BaixarEstoque(3);

        Assert.Equal(7, produto.Estoque);
    }


    [Fact]
    public void BaixarEstoque_QuantidadeMaiorQueEstoque_DeveLancarExcecao()
    {
        // Arrange
        var produto = new Produto(
            "Produto",
            "Produto de teste",
            100,
            5);

        // Act & Assert
        Assert.Throws<ConflitoOperacaoException>(
            () => produto.BaixarEstoque(10));
    }


    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void BaixarEstoque_QuantidadeInvalida_DeveLancarExcecao(int quantidade)
    {
        var produto = new Produto("Produto", "Descrição", 100m, 10);

        Assert.Throws<ArgumentException>(
            () => produto.BaixarEstoque(quantidade));
    }

    [Fact]
    public void ReporEstoque_QuantidadeValida_DeveAtualizarEstoque()
    {
        var produto = new Produto("Produto", "Descrição", 100m, 5);

        produto.ReporEstoque(3);

        Assert.Equal(8, produto.Estoque);
    }

    [Fact]
    public void Desativar_DeveDefinirProdutoComoInativo()
    {
        var produto = new Produto("Produto", "Descrição", 100m, 5);

        produto.Desativar();

        Assert.False(produto.Ativo);
    }
}
