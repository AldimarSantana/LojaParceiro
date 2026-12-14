using ApiLojaParceiros.Aplicacao.Contratos.Persistencia;
using ApiLojaParceiros.Aplicacao.DTOs.Clientes;
using ApiLojaParceiros.Aplicacao.Idempotencia;
using ApiLojaParceiros.Dominio.Entidades;
using ApiLojaParceiros.Dominio.Excecoes;
using Moq;

namespace ApiLojaParceiros.TestesUnitarios.Aplicacao.Idempotencia;

public class ServicoIdempotenciaTestes
{
    [Fact]
    public async Task TentarObterResultado_SemChave_DeveRetornarNulo()
    {
        var repositorio = new Mock<IRepositorioIdempotencia>();
        var servico = new ServicoIdempotencia(repositorio.Object);

        var resultado = await servico.TentarObterResultadoAsync<ClienteDTO>(
            OperacoesIdempotencia.CriarCliente,
            null,
            new { Nome = "João" });

        Assert.Null(resultado);
        repositorio.Verify(
            r => r.ObterPorOperacaoEChaveAsync(
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task TentarObterResultado_ChaveExistenteComMesmoPayload_DeveDesserializar()
    {
        var dto = new ClienteDTO(
            Guid.NewGuid(),
            "João da Silva",
            "joao@email.com",
            "52998224725",
            "11999999999",
            DateTime.UtcNow,
            true);

        var repositorio = new Mock<IRepositorioIdempotencia>();
        var servico = new ServicoIdempotencia(repositorio.Object);

        RegistroIdempotencia? persistido = null;

        repositorio
            .Setup(r => r.Adicionar(It.IsAny<RegistroIdempotencia>()))
            .Callback<RegistroIdempotencia>(r => persistido = r);

        servico.Registrar(
            OperacoesIdempotencia.CriarCliente,
            "chave-1",
            dto,
            dto);

        Assert.NotNull(persistido);

        repositorio
            .Setup(r => r.ObterPorOperacaoEChaveAsync(
                OperacoesIdempotencia.CriarCliente,
                "chave-1",
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(persistido);

        var resultado = await servico.TentarObterResultadoAsync<ClienteDTO>(
            OperacoesIdempotencia.CriarCliente,
            "chave-1",
            dto);

        Assert.NotNull(resultado);
        Assert.Equal(dto.Id, resultado.Id);
        Assert.Equal(dto.Email, resultado.Email);
    }

    [Fact]
    public async Task TentarObterResultado_ChaveExistenteComPayloadDiferente_DeveLancarConflito()
    {
        var original = new ClienteDTO(
            Guid.NewGuid(),
            "João da Silva",
            "joao@email.com",
            "52998224725",
            "11999999999",
            DateTime.UtcNow,
            true);

        var repositorio = new Mock<IRepositorioIdempotencia>();
        RegistroIdempotencia? persistido = null;

        repositorio
            .Setup(r => r.Adicionar(It.IsAny<RegistroIdempotencia>()))
            .Callback<RegistroIdempotencia>(r => persistido = r);

        var servico = new ServicoIdempotencia(repositorio.Object);

        servico.Registrar(
            OperacoesIdempotencia.CriarCliente,
            "chave-1",
            original,
            original);

        repositorio
            .Setup(r => r.ObterPorOperacaoEChaveAsync(
                OperacoesIdempotencia.CriarCliente,
                "chave-1",
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(persistido);

        var payloadDiferente = original with { Nome = "Outro Nome" };

        await Assert.ThrowsAsync<ConflitoOperacaoException>(
            () => servico.TentarObterResultadoAsync<ClienteDTO>(
                OperacoesIdempotencia.CriarCliente,
                "chave-1",
                payloadDiferente));
    }

    [Fact]
    public void Registrar_SemChave_NaoDevePersistir()
    {
        var repositorio = new Mock<IRepositorioIdempotencia>();
        var servico = new ServicoIdempotencia(repositorio.Object);

        servico.Registrar(
            OperacoesIdempotencia.CriarCliente,
            "   ",
            new { Nome = "João" },
            new ClienteDTO(
                Guid.NewGuid(),
                "João",
                "joao@email.com",
                "52998224725",
                "11999999999",
                DateTime.UtcNow,
                true));

        repositorio.Verify(
            r => r.Adicionar(It.IsAny<RegistroIdempotencia>()),
            Times.Never);
    }
}
