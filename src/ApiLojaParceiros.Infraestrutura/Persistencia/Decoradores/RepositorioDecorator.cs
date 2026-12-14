
using ApiLojaParceiros.Aplicacao.Contratos.Persistencia;
using Microsoft.Extensions.Logging;
using System.Diagnostics;

namespace ApiLojaParceiros.Infraestrutura.Persistencia.Decoradores;

public abstract class RepositorioDecorator<T> : IRepositorio<T>
    where T : class
{
    private readonly IRepositorio<T> _repositorio;
    private readonly ILogger _logger;

    protected RepositorioDecorator(
        IRepositorio<T> repositorio,
        ILogger logger)
    {
        _repositorio = repositorio;
        _logger = logger;
    }

    protected async Task<TResult> ExecutarAsync<TResult>(
        string operacao,
        Func<Task<TResult>> acao)
    {
        var cronometro = Stopwatch.StartNew();

        try
        {
            _logger.LogInformation(
                "Iniciando operação {Operacao} no repositório {Repositorio}.",
                operacao,
                typeof(T).Name);

            var resultado = await acao();

            cronometro.Stop();

            _logger.LogInformation(
                "Operação {Operacao} concluída no repositório {Repositorio} em {Tempo} ms.",
                operacao,
                typeof(T).Name,
                cronometro.ElapsedMilliseconds);

            return resultado;
        }
        catch (Exception ex)
        {
            cronometro.Stop();

            _logger.LogError(
                ex,
                "Erro na operação {Operacao} do repositório {Repositorio}, após {Tempo} ms.",
                operacao,
                typeof(T).Name,
                cronometro.ElapsedMilliseconds);

            throw;
        }
    }

    protected void Executar(
        string operacao,
        Action acao)
    {
        var cronometro = Stopwatch.StartNew();

        try
        {
            _logger.LogInformation(
                "Iniciando operação {Operacao} no repositório {Repositorio}.",
                operacao,
                typeof(T).Name);

            acao();

            cronometro.Stop();

            _logger.LogInformation(
                "Operação {Operacao} concluída no repositório {Repositorio} em {Tempo} ms.",
                operacao,
                typeof(T).Name,
                cronometro.ElapsedMilliseconds);
        }
        catch (Exception ex)
        {
            cronometro.Stop();

            _logger.LogError(
                ex,
                "Erro na operação {Operacao} do repositório {Repositorio}, após {Tempo} ms.",
                operacao,
                typeof(T).Name,
                cronometro.ElapsedMilliseconds);

            throw;
        }
    }

    public Task<T?> ObterPorIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return ExecutarAsync(
            nameof(ObterPorIdAsync),
            () => _repositorio.ObterPorIdAsync(id, cancellationToken));
    }

    public Task<IReadOnlyList<T>> ObterTodosAsync(
        CancellationToken cancellationToken = default)
    {
        return ExecutarAsync(
            nameof(ObterTodosAsync),
            () => _repositorio.ObterTodosAsync(cancellationToken));
    }

    public Task<int> ContarAsync(
        CancellationToken cancellationToken = default)
    {
        return ExecutarAsync(
            nameof(ContarAsync),
            () => _repositorio.ContarAsync(cancellationToken));
    }

    public void Adicionar(T entidade)
    {
        Executar(
            nameof(Adicionar),
            () => _repositorio.Adicionar(entidade));
    }

    public void Atualizar(T entidade)
    {
        Executar(
            nameof(Atualizar),
            () => _repositorio.Atualizar(entidade));
    }

    public void Remover(T entidade)
    {
        Executar(
            nameof(Remover),
            () => _repositorio.Remover(entidade));
    }
}
