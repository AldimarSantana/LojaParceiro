using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using ApiLojaParceiros.Aplicacao.Contratos.Idempotencia;
using ApiLojaParceiros.Aplicacao.Contratos.Persistencia;
using ApiLojaParceiros.Dominio.Entidades;
using ApiLojaParceiros.Dominio.Excecoes;

namespace ApiLojaParceiros.Aplicacao.Idempotencia;

public class ServicoIdempotencia : IServicoIdempotencia
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true
    };

    private readonly IRepositorioIdempotencia _repositorio;

    public ServicoIdempotencia(IRepositorioIdempotencia repositorio)
    {
        _repositorio = repositorio;
    }

    public async Task<TResult?> TentarObterResultadoAsync<TResult>(
        string operacao,
        string? chave,
        object payload,
        CancellationToken cancellationToken = default)
    {
        if (!TentarNormalizarChave(chave, out var chaveNormalizada))
            return default;

        var registro = await _repositorio.ObterPorOperacaoEChaveAsync(
            operacao,
            chaveNormalizada,
            cancellationToken);

        if (registro is null)
            return default;

        var hashAtual = CalcularHash(payload);

        if (!string.Equals(
            registro.HashRequisicao,
            hashAtual,
            StringComparison.Ordinal))
        {
            throw new ConflitoOperacaoException(
                "A chave de idempotência já foi utilizada com outro payload.");
        }

        var resultado = JsonSerializer.Deserialize<TResult>(
            registro.RespostaJson,
            JsonOptions);

        if (resultado is null)
            throw new InvalidOperationException(
                "Não foi possível recuperar o resultado idempotente.");

        return resultado;
    }

    public void Registrar<TResult>(
        string operacao,
        string? chave,
        object payload,
        TResult resultado)
    {
        if (!TentarNormalizarChave(chave, out var chaveNormalizada))
            return;

        if (resultado is null)
            throw new ArgumentNullException(nameof(resultado));

        var registro = new RegistroIdempotencia(
            operacao,
            chaveNormalizada,
            CalcularHash(payload),
            JsonSerializer.Serialize(resultado, JsonOptions));

        _repositorio.Adicionar(registro);
    }

    private static bool TentarNormalizarChave(
        string? chave,
        out string chaveNormalizada)
    {
        chaveNormalizada = chave?.Trim() ?? string.Empty;
        return chaveNormalizada.Length > 0;
    }

    private static string CalcularHash(object payload)
    {
        var json = JsonSerializer.Serialize(payload, JsonOptions);
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(json));
        return Convert.ToHexString(bytes);
    }
}
