using ApiLojaParceiros.Dominio.Excecoes;
using Microsoft.AspNetCore.Mvc;

namespace ApiLojaParceiros.API.Middlewares;

public class TratamentoExcecoesMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<TratamentoExcecoesMiddleware> _logger;

    public TratamentoExcecoesMiddleware(
        RequestDelegate next,
        ILogger<TratamentoExcecoesMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Erro não tratado durante a execução da requisição.");

            await TratarExcecaoAsync(context, ex);
        }
    }

    private static async Task TratarExcecaoAsync(
        HttpContext context,
        Exception exception)
    {
        var (statusCode, titulo) = exception switch
        {
            KeyNotFoundException =>
                (StatusCodes.Status404NotFound, "Registro não encontrado"),

            ArgumentException =>
                (StatusCodes.Status400BadRequest, "Dados inválidos"),

            ConflitoOperacaoException =>
                (StatusCodes.Status409Conflict, "Conflito de operação"),

            _ =>
                (StatusCodes.Status500InternalServerError, "Erro interno")
        };

        var problemDetails = new ProblemDetails
        {
            Status = statusCode,
            Title = titulo,
            Detail = statusCode == 500
                ? "Ocorreu um erro interno. Tente novamente mais tarde."
                : exception.Message,
            Instance = context.Request.Path
        };

        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/problem+json";

        await context.Response.WriteAsJsonAsync(problemDetails);
    }
}