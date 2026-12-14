
using ApiLojaParceiros.Aplicacao.Contratos.Idempotencia;
using ApiLojaParceiros.Aplicacao.Contratos.Persistencia;
using ApiLojaParceiros.Aplicacao.DTOs.Produtos;
using ApiLojaParceiros.Aplicacao.Features.Produtos.Comandos;
using ApiLojaParceiros.Dominio.Entidades;
using Moq;

namespace ApiLojaParceiros.TestesUnitarios.Aplicacao.Features.Produtos.Comandos;

public class HandlersProdutosTestes
{
    private const string Nome = "Notebook";
    private const string Descricao = "Notebook para testes";
    private const decimal Preco = 3500m;
    private const int Estoque = 10;

    [Fact]
    public async Task CriarProduto_DeveAdicionarESalvarProduto()
    {
        var repositorio = new Mock<IRepositorioProduto>();
        var unidadeDeTrabalho = new Mock<IUnidadeDeTrabalho>();

        unidadeDeTrabalho
            .Setup(u => u.SalvarAlteracoesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        var handler = new CriarProdutoHandler(
            repositorio.Object,
            unidadeDeTrabalho.Object,
            CriarServicoIdempotenciaSemReplay().Object);
        var command = new CriarProdutoCommand(
            new CriarProdutoDTO(Nome, Descricao, Preco, Estoque));

        var resultado = await handler.Handle(command);

        Assert.NotEqual(Guid.Empty, resultado.Id);
        Assert.Equal(Nome, resultado.Nome);
        Assert.Equal(Descricao, resultado.Descricao);
        Assert.Equal(Preco, resultado.Preco);
        Assert.Equal(Estoque, resultado.Estoque);
        Assert.True(resultado.Ativo);

        repositorio.Verify(
            r => r.Adicionar(It.Is<Produto>(p =>
                p.Nome == Nome &&
                p.Preco == Preco &&
                p.Estoque == Estoque)),
            Times.Once);

        unidadeDeTrabalho.Verify(
            u => u.SalvarAlteracoesAsync(It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task AtualizarProduto_DeveAlterarDadosESalvar()
    {
        var produto = new Produto(
            "Produto Antigo", "Descrição antiga", 100m, 5);

        var repositorio = new Mock<IRepositorioProduto>();
        var unidadeDeTrabalho = new Mock<IUnidadeDeTrabalho>();

        repositorio
            .Setup(r => r.ObterPorIdAsync(
                produto.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(produto);

        unidadeDeTrabalho
            .Setup(u => u.SalvarAlteracoesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        var handler = new AtualizarProdutoHandler(repositorio.Object, unidadeDeTrabalho.Object);

        var command = new AtualizarProdutoCommand(
            produto.Id,
            new AtualizarProdutoDTO(Nome, Descricao, Preco));

        await handler.Handle(command);

        Assert.Equal(Nome, produto.Nome);
        Assert.Equal(Descricao, produto.Descricao);
        Assert.Equal(Preco, produto.Preco);

        // A atualização não deve alterar o estoque.
        Assert.Equal(5, produto.Estoque);

        repositorio.Verify(r => r.Atualizar(produto), Times.Once);
        unidadeDeTrabalho.Verify(
            u => u.SalvarAlteracoesAsync(It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task AtualizarProduto_ProdutoInexistente_DeveLancarExcecao()
    {
        var repositorio = new Mock<IRepositorioProduto>();
        var unidadeDeTrabalho = new Mock<IUnidadeDeTrabalho>();
        var id = Guid.NewGuid();

        repositorio
            .Setup(r => r.ObterPorIdAsync(
                id, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Produto?)null);

        var handler = new AtualizarProdutoHandler(repositorio.Object, unidadeDeTrabalho.Object);

        var command = new AtualizarProdutoCommand(
            id,
            new AtualizarProdutoDTO(Nome, Descricao, Preco));

        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => handler.Handle(command));

        repositorio.Verify(r => r.Atualizar(It.IsAny<Produto>()), Times.Never);
        unidadeDeTrabalho.Verify(
            u => u.SalvarAlteracoesAsync(It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task DesativarProduto_DeveDesativarESalvar()
    {
        var produto = new Produto(Nome, Descricao, Preco, Estoque);

        var repositorio = new Mock<IRepositorioProduto>();
        var unidadeDeTrabalho = new Mock<IUnidadeDeTrabalho>();

        repositorio
            .Setup(r => r.ObterPorIdAsync(
                produto.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(produto);

        unidadeDeTrabalho
            .Setup(u => u.SalvarAlteracoesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        var handler = new DesativarProdutoHandler(repositorio.Object, unidadeDeTrabalho.Object);

        await handler.Handle(new DesativarProdutoCommand(produto.Id));

        Assert.False(produto.Ativo);

        repositorio.Verify(r => r.Atualizar(produto), Times.Once);
        unidadeDeTrabalho.Verify(
            u => u.SalvarAlteracoesAsync(It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task DesativarProduto_ProdutoInexistente_DeveLancarExcecao()
    {
        var repositorio = new Mock<IRepositorioProduto>();
        var unidadeDeTrabalho = new Mock<IUnidadeDeTrabalho>();
        var id = Guid.NewGuid();

        repositorio
            .Setup(r => r.ObterPorIdAsync(
                id, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Produto?)null);

        var handler = new DesativarProdutoHandler(repositorio.Object, unidadeDeTrabalho.Object);

        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => handler.Handle(new DesativarProdutoCommand(id)));

        repositorio.Verify(r => r.Atualizar(It.IsAny<Produto>()), Times.Never);
        unidadeDeTrabalho.Verify(
            u => u.SalvarAlteracoesAsync(It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task CriarProduto_QuandoSalvarFalhar_DevePropagarExcecao()
    {
        var repositorio = new Mock<IRepositorioProduto>();
        var unidadeDeTrabalho = new Mock<IUnidadeDeTrabalho>();

        unidadeDeTrabalho
            .Setup(u => u.SalvarAlteracoesAsync(It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("Falha ao salvar"));

        var handler = new CriarProdutoHandler(
            repositorio.Object,
            unidadeDeTrabalho.Object,
            CriarServicoIdempotenciaSemReplay().Object);
        var command = new CriarProdutoCommand(
            new CriarProdutoDTO(Nome, Descricao, Preco, Estoque));

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => handler.Handle(command));

        repositorio.Verify(r => r.Adicionar(It.IsAny<Produto>()), Times.Once);
    }

    [Fact]
    public async Task CriarProduto_ComChaveJaProcessada_DeveRetornarResultadoPersistido()
    {
        var produtoExistente = new ProdutoDTO(
            Guid.NewGuid(),
            Nome,
            Descricao,
            Preco,
            Estoque,
            true,
            DateTime.UtcNow);

        var repositorio = new Mock<IRepositorioProduto>();
        var unidadeDeTrabalho = new Mock<IUnidadeDeTrabalho>();
        var idempotencia = new Mock<IServicoIdempotencia>();

        idempotencia
            .Setup(s => s.TentarObterResultadoAsync<ProdutoDTO>(
                It.IsAny<string>(),
                "chave-produto",
                It.IsAny<object>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(produtoExistente);

        var handler = new CriarProdutoHandler(
            repositorio.Object,
            unidadeDeTrabalho.Object,
            idempotencia.Object);

        var resultado = await handler.Handle(
            new CriarProdutoCommand(
                new CriarProdutoDTO(Nome, Descricao, Preco, Estoque),
                "chave-produto"));

        Assert.Equal(produtoExistente.Id, resultado.Id);

        repositorio.Verify(r => r.Adicionar(It.IsAny<Produto>()), Times.Never);
        unidadeDeTrabalho.Verify(
            u => u.SalvarAlteracoesAsync(It.IsAny<CancellationToken>()),
            Times.Never);
    }

    private static Mock<IServicoIdempotencia> CriarServicoIdempotenciaSemReplay()
    {
        var idempotencia = new Mock<IServicoIdempotencia>();

        idempotencia
            .Setup(s => s.TentarObterResultadoAsync<ProdutoDTO>(
                It.IsAny<string>(),
                It.IsAny<string?>(),
                It.IsAny<object>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((ProdutoDTO?)null);

        return idempotencia;
    }
}
