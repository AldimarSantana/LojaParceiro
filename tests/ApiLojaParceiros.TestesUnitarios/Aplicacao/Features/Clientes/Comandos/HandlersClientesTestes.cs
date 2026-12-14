
using ApiLojaParceiros.Aplicacao.Contratos.Idempotencia;
using ApiLojaParceiros.Aplicacao.Contratos.Persistencia;
using ApiLojaParceiros.Aplicacao.DTOs.Clientes;
using ApiLojaParceiros.Aplicacao.Features.Clientes.Comandos;
using ApiLojaParceiros.Dominio.Entidades;
using ApiLojaParceiros.Dominio.Excecoes;
using Moq;

namespace ApiLojaParceiros.TestesUnitarios.Aplicacao.Features.Clientes.Comandos;

public class HandlersClientesTestes
{
    private const string Nome = "João da Silva";
    private const string Email = "joao@email.com";
    private const string Cpf = "52998224725";
    private const string Telefone = "11999999999";

    [Fact]
    public async Task CriarCliente_DeveAdicionarESalvarCliente()
    {
        var repositorio = new Mock<IRepositorioCliente>();
        var unidadeDeTrabalho = new Mock<IUnidadeDeTrabalho>();
       
        unidadeDeTrabalho
            .Setup(u => u.SalvarAlteracoesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        var handler = new CriarClienteHandler(
            repositorio.Object,
            unidadeDeTrabalho.Object,
            CriarServicoIdempotenciaSemReplay().Object);
        var command = new CriarClienteCommand(
            new CriarClienteDTO(Nome, Email, Cpf, Telefone));

        var resultado = await handler.Handle(command);

        Assert.NotEqual(Guid.Empty, resultado.Id);
        Assert.Equal(Nome, resultado.Nome);
        Assert.Equal(Email, resultado.Email);
        Assert.Equal(Cpf, resultado.CPF);
        Assert.Equal(Telefone, resultado.Telefone);
        Assert.True(resultado.Ativo);

        repositorio.Verify(
            r => r.Adicionar(It.Is<Cliente>(c =>
                c.Nome == Nome &&
                c.Email == Email &&
                c.CPF == Cpf)),
            Times.Once);

        unidadeDeTrabalho.Verify(
            u => u.SalvarAlteracoesAsync(It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task AtualizarCliente_DeveAlterarDadosESalvar()
    {
        var cliente = new Cliente(
            "Nome Antigo", "antigo@email.com", Cpf, "11988888888");

        var repositorio = new Mock<IRepositorioCliente>();
        var unidadeDeTrabalho = new Mock<IUnidadeDeTrabalho>();

        repositorio
            .Setup(r => r.ObterPorIdAsync(
                cliente.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(cliente);

        unidadeDeTrabalho
            .Setup(u => u.SalvarAlteracoesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        var handler = new AtualizarClienteHandler(repositorio.Object, unidadeDeTrabalho.Object);

        var command = new AtualizarClienteCommand(
            cliente.Id,
            new AtualizarClienteDTO(Nome, Email, Cpf, Telefone));

        await handler.Handle(command);

        Assert.Equal(Nome, cliente.Nome);
        Assert.Equal(Email, cliente.Email);
        Assert.Equal(Cpf, cliente.CPF);
        Assert.Equal(Telefone, cliente.Telefone);

        repositorio.Verify(r => r.Atualizar(cliente), Times.Once);
        unidadeDeTrabalho.Verify(
            u => u.SalvarAlteracoesAsync(It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task AtualizarCliente_ClienteInexistente_DeveLancarExcecao()
    {
        var repositorio = new Mock<IRepositorioCliente>();
        var unidadeDeTrabalho = new Mock<IUnidadeDeTrabalho>();
        var id = Guid.NewGuid();

        repositorio
            .Setup(r => r.ObterPorIdAsync(
                id, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Cliente?)null);

        var handler = new AtualizarClienteHandler(repositorio.Object, unidadeDeTrabalho.Object);

        var command = new AtualizarClienteCommand(
            id,
            new AtualizarClienteDTO(Nome, Email, Cpf, Telefone));

        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => handler.Handle(command));

        repositorio.Verify(r => r.Atualizar(It.IsAny<Cliente>()), Times.Never);
        unidadeDeTrabalho.Verify(
            u => u.SalvarAlteracoesAsync(It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task DesativarCliente_DeveDesativarESalvar()
    {
        var cliente = new Cliente(Nome, Email, Cpf, Telefone);

        var repositorio = new Mock<IRepositorioCliente>();
        var unidadeDeTrabalho = new Mock<IUnidadeDeTrabalho>();
        repositorio
            .Setup(r => r.ObterPorIdAsync(
                cliente.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(cliente);

        unidadeDeTrabalho
            .Setup(u => u.SalvarAlteracoesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        var handler = new DesativarClienteHandler(repositorio.Object, unidadeDeTrabalho.Object);

        await handler.Handle(new DesativarClienteCommand(cliente.Id));

        Assert.False(cliente.Ativo);

        repositorio.Verify(r => r.Atualizar(cliente), Times.Once);
        unidadeDeTrabalho.Verify(
            u => u.SalvarAlteracoesAsync(It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task DesativarCliente_ClienteInexistente_DeveLancarExcecao()
    {
        var repositorio = new Mock<IRepositorioCliente>();
        var unidadeDeTrabalho = new Mock<IUnidadeDeTrabalho>();
        var id = Guid.NewGuid();

        repositorio
            .Setup(r => r.ObterPorIdAsync(
                id, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Cliente?)null);

        var handler = new DesativarClienteHandler(repositorio.Object, unidadeDeTrabalho.Object);

        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => handler.Handle(new DesativarClienteCommand(id)));

        repositorio.Verify(r => r.Atualizar(It.IsAny<Cliente>()), Times.Never);
        unidadeDeTrabalho.Verify(
            u => u.SalvarAlteracoesAsync(It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task CriarCliente_QuandoSalvarFalhar_DevePropagarExcecao()
    {
        var repositorio = new Mock<IRepositorioCliente>();
        var unidadeDeTrabalho = new Mock<IUnidadeDeTrabalho>();
        unidadeDeTrabalho
            .Setup(u => u.SalvarAlteracoesAsync(It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("Falha ao salvar"));

        var handler = new CriarClienteHandler(
            repositorio.Object,
            unidadeDeTrabalho.Object,
            CriarServicoIdempotenciaSemReplay().Object);
        var command = new CriarClienteCommand(
            new CriarClienteDTO(Nome, Email, Cpf, Telefone));

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => handler.Handle(command));

        repositorio.Verify(r => r.Adicionar(It.IsAny<Cliente>()), Times.Once);
    }

    [Fact]
    public async Task CriarCliente_ComChaveJaProcessada_DeveRetornarResultadoPersistido()
    {
        var clienteExistente = new ClienteDTO(
            Guid.NewGuid(),
            Nome,
            Email,
            Cpf,
            Telefone,
            DateTime.UtcNow,
            true);

        var repositorio = new Mock<IRepositorioCliente>();
        var unidadeDeTrabalho = new Mock<IUnidadeDeTrabalho>();
        var idempotencia = new Mock<IServicoIdempotencia>();

        idempotencia
            .Setup(s => s.TentarObterResultadoAsync<ClienteDTO>(
                It.IsAny<string>(),
                "chave-cliente",
                It.IsAny<object>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(clienteExistente);

        var handler = new CriarClienteHandler(
            repositorio.Object,
            unidadeDeTrabalho.Object,
            idempotencia.Object);

        var resultado = await handler.Handle(
            new CriarClienteCommand(
                new CriarClienteDTO(Nome, Email, Cpf, Telefone),
                "chave-cliente"));

        Assert.Equal(clienteExistente.Id, resultado.Id);

        repositorio.Verify(r => r.Adicionar(It.IsAny<Cliente>()), Times.Never);
        unidadeDeTrabalho.Verify(
            u => u.SalvarAlteracoesAsync(It.IsAny<CancellationToken>()),
            Times.Never);
        idempotencia.Verify(
            s => s.Registrar(
                It.IsAny<string>(),
                It.IsAny<string?>(),
                It.IsAny<object>(),
                It.IsAny<ClienteDTO>()),
            Times.Never);
    }

    [Fact]
    public async Task CriarCliente_ComChaveEmConflito_DevePropagarExcecao()
    {
        var repositorio = new Mock<IRepositorioCliente>();
        var unidadeDeTrabalho = new Mock<IUnidadeDeTrabalho>();
        var idempotencia = new Mock<IServicoIdempotencia>();

        idempotencia
            .Setup(s => s.TentarObterResultadoAsync<ClienteDTO>(
                It.IsAny<string>(),
                "chave-cliente",
                It.IsAny<object>(),
                It.IsAny<CancellationToken>()))
            .ThrowsAsync(new ConflitoOperacaoException(
                "A chave de idempotência já foi utilizada com outro payload."));

        var handler = new CriarClienteHandler(
            repositorio.Object,
            unidadeDeTrabalho.Object,
            idempotencia.Object);

        await Assert.ThrowsAsync<ConflitoOperacaoException>(
            () => handler.Handle(
                new CriarClienteCommand(
                    new CriarClienteDTO(Nome, Email, Cpf, Telefone),
                    "chave-cliente")));

        repositorio.Verify(r => r.Adicionar(It.IsAny<Cliente>()), Times.Never);
    }

    private static Mock<IServicoIdempotencia> CriarServicoIdempotenciaSemReplay()
    {
        var idempotencia = new Mock<IServicoIdempotencia>();

        idempotencia
            .Setup(s => s.TentarObterResultadoAsync<ClienteDTO>(
                It.IsAny<string>(),
                It.IsAny<string?>(),
                It.IsAny<object>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((ClienteDTO?)null);

        return idempotencia;
    }
}
