namespace ApiLojaParceiros.Dominio.Entidades;

public class RegistroIdempotencia
{
    public Guid Id { get; private set; }
    public string Operacao { get; private set; } = string.Empty;
    public string Chave { get; private set; } = string.Empty;
    public string HashRequisicao { get; private set; } = string.Empty;
    public string RespostaJson { get; private set; } = string.Empty;
    public DateTime DataRegistro { get; private set; }

    private RegistroIdempotencia() { }

    public RegistroIdempotencia(
        string operacao,
        string chave,
        string hashRequisicao,
        string respostaJson)
    {
        if (string.IsNullOrWhiteSpace(operacao))
            throw new ArgumentException("A operação é obrigatória.", nameof(operacao));

        if (string.IsNullOrWhiteSpace(chave))
            throw new ArgumentException("A chave de idempotência é obrigatória.", nameof(chave));

        if (string.IsNullOrWhiteSpace(hashRequisicao))
            throw new ArgumentException("O hash da requisição é obrigatório.", nameof(hashRequisicao));

        if (string.IsNullOrWhiteSpace(respostaJson))
            throw new ArgumentException("A resposta persistida é obrigatória.", nameof(respostaJson));

        Id = Guid.NewGuid();
        Operacao = operacao.Trim();
        Chave = chave.Trim();
        HashRequisicao = hashRequisicao.Trim();
        RespostaJson = respostaJson;
        DataRegistro = DateTime.UtcNow;
    }
}
