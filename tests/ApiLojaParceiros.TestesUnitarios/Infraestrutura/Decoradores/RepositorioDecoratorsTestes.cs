
using ApiLojaParceiros.Aplicacao.Contratos.Persistencia;
using ApiLojaParceiros.Dominio.Entidades;
using ApiLojaParceiros.Infraestrutura.Persistencia.Decoradores;
using Microsoft.Extensions.Logging;
using Moq;

namespace ApiLojaParceiros.TestesUnitarios.Infraestrutura.Decoradores;

public class RepositorioClienteDecoratorTestes
{
    [Fact]
    public async Task BuscarPorNomeAsync_DeveDelegarAoRepositorioOriginal()
    {
        var repositorio = new Mock<IRepositorioCliente>();
        var logger = new LoggerDeTeste<RepositorioClienteDecorator>();

        IReadOnlyList<Cliente> clientes = Array.Empty<Cliente>();

        repositorio
            .Setup(r => r.BuscarPorNomeAsync(
                "João", It.IsAny<CancellationToken>()))
            .ReturnsAsync(clientes);

        var decorator = new RepositorioClienteDecorator(
            repositorio.Object, logger);

        var resultado = await decorator.BuscarPorNomeAsync("João");

        Assert.Same(clientes, resultado);

        repositorio.Verify(r => r.BuscarPorNomeAsync(
            "João", It.IsAny<CancellationToken>()), Times.Once);

        Assert.Contains(LogLevel.Information, logger.Niveis);
    }

    [Fact]
    public async Task ContarAsync_DeveDelegarAoRepositorioOriginal()
    {
        var repositorio = new Mock<IRepositorioCliente>();
        var logger = new LoggerDeTeste<RepositorioClienteDecorator>();

        repositorio
            .Setup(r => r.ContarAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(5);

        var decorator = new RepositorioClienteDecorator(
            repositorio.Object, logger);

        var resultado = await decorator.ContarAsync();

        Assert.Equal(5, resultado);

        repositorio.Verify(r => r.ContarAsync(
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task BuscarPorNomeAsync_QuandoORepositorioFalhar_DevePropagarExcecaoERegistrarErro()
    {
        var repositorio = new Mock<IRepositorioCliente>();
        var logger = new LoggerDeTeste<RepositorioClienteDecorator>();

        repositorio
            .Setup(r => r.BuscarPorNomeAsync(
                It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("Erro de teste"));

        var decorator = new RepositorioClienteDecorator(
            repositorio.Object, logger);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => decorator.BuscarPorNomeAsync("João"));

        Assert.Contains(LogLevel.Error, logger.Niveis);
    }

    [Fact]
    public void Adicionar_QuandoORepositorioFalhar_DevePropagarExcecaoERegistrarErro()
    {
        var repositorio = new Mock<IRepositorioCliente>();
        var logger = new LoggerDeTeste<RepositorioClienteDecorator>();

        repositorio
            .Setup(r => r.Adicionar(It.IsAny<Cliente>()))
            .Throws(new InvalidOperationException("Erro de teste"));

        var decorator = new RepositorioClienteDecorator(
            repositorio.Object, logger);

        Assert.Throws<InvalidOperationException>(
            () => decorator.Adicionar(null!));

        Assert.Contains(LogLevel.Error, logger.Niveis);
    }
}

public class RepositorioProdutoDecoratorTestes
{
    [Fact]
    public async Task BuscarPorNomeAsync_DeveDelegarAoRepositorioOriginal()
    {
        var repositorio = new Mock<IRepositorioProduto>();
        var logger = new LoggerDeTeste<RepositorioProdutoDecorator>();

        IReadOnlyList<Produto> produtos = Array.Empty<Produto>();

        repositorio
            .Setup(r => r.BuscarPorNomeAsync(
                "Notebook", It.IsAny<CancellationToken>()))
            .ReturnsAsync(produtos);

        var decorator = new RepositorioProdutoDecorator(
            repositorio.Object, logger);

        var resultado = await decorator.BuscarPorNomeAsync("Notebook");

        Assert.Same(produtos, resultado);

        repositorio.Verify(r => r.BuscarPorNomeAsync(
            "Notebook", It.IsAny<CancellationToken>()), Times.Once);

        Assert.Contains(LogLevel.Information, logger.Niveis);
    }

    [Fact]
    public void Adicionar_DeveDelegarAoRepositorioOriginal()
    {
        // Arrange
        var repositorio = new Mock<IRepositorioProduto>();
        var logger = new LoggerDeTeste<RepositorioProdutoDecorator>();

        var produto = new Produto(
            "Notebook",
            "Notebook de teste",
            3500,
            10);

        var decorator = new RepositorioProdutoDecorator(
            repositorio.Object,
            logger);

        // Act
        decorator.Adicionar(produto);

        // Assert
        repositorio.Verify(
            r => r.Adicionar(produto),
            Times.Once);
    }


    [Fact]
    public async Task BuscarPorNomeAsync_QuandoORepositorioFalhar_DevePropagarExcecaoERegistrarErro()
    {
        var repositorio = new Mock<IRepositorioProduto>();
        var logger = new LoggerDeTeste<RepositorioProdutoDecorator>();

        repositorio
            .Setup(r => r.BuscarPorNomeAsync(
                It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("Erro de teste"));

        var decorator = new RepositorioProdutoDecorator(
            repositorio.Object, logger);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => decorator.BuscarPorNomeAsync("Notebook"));

        Assert.Contains(LogLevel.Error, logger.Niveis);
    }
}

public class RepositorioPedidoDecoratorTestes
{
    [Fact]
    public async Task ObterPorIdComItensAsync_DeveDelegarAoRepositorioOriginal()
    {
        var repositorio = new Mock<IRepositorioPedido>();
        var logger = new LoggerDeTeste<RepositorioPedidoDecorator>();

        var id = Guid.NewGuid();

        repositorio
            .Setup(r => r.ObterPorIdComItensAsync(
                id, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Pedido?)null);

        var decorator = new RepositorioPedidoDecorator(
            repositorio.Object, logger);

        var resultado = await decorator.ObterPorIdComItensAsync(id);

        Assert.Null(resultado);

        repositorio.Verify(r => r.ObterPorIdComItensAsync(
            id, It.IsAny<CancellationToken>()), Times.Once);

        Assert.Contains(LogLevel.Information, logger.Niveis);
    }

    [Fact]
    public async Task ContarAsync_DeveDelegarAoRepositorioOriginal()
    {
        var repositorio = new Mock<IRepositorioPedido>();
        var logger = new LoggerDeTeste<RepositorioPedidoDecorator>();

        repositorio
            .Setup(r => r.ContarAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(3);

        var decorator = new RepositorioPedidoDecorator(
            repositorio.Object, logger);

        var resultado = await decorator.ContarAsync();

        Assert.Equal(3, resultado);

        repositorio.Verify(r => r.ContarAsync(
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ObterPorIdComItensAsync_QuandoORepositorioFalhar_DevePropagarExcecaoERegistrarErro()
    {
        var repositorio = new Mock<IRepositorioPedido>();
        var logger = new LoggerDeTeste<RepositorioPedidoDecorator>();

        repositorio
            .Setup(r => r.ObterPorIdComItensAsync(
                It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("Erro de teste"));

        var decorator = new RepositorioPedidoDecorator(
            repositorio.Object, logger);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => decorator.ObterPorIdComItensAsync(Guid.NewGuid()));

        Assert.Contains(LogLevel.Error, logger.Niveis);
    }
}

// Logger simples para capturar os níveis de log emitidos pelo Decorator.
internal class LoggerDeTeste<T> : ILogger<T>
{
    public List<LogLevel> Niveis { get; } = [];

    public IDisposable? BeginScope<TState>(TState state)
        where TState : notnull
    {
        return EscopoNulo.Instancia;
    }

    public bool IsEnabled(LogLevel logLevel) => true;

    public void Log<TState>(
        LogLevel logLevel,
        EventId eventId,
        TState state,
        Exception? exception,
        Func<TState, Exception?, string> formatter)
    {
        Niveis.Add(logLevel);
    }

    private sealed class EscopoNulo : IDisposable
    {
        public static readonly EscopoNulo Instancia = new();

        public void Dispose()
        {
        }
    }
}
