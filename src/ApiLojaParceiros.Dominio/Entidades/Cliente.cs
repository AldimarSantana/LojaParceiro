
namespace ApiLojaParceiros.Dominio.Entidades;

public class Cliente
{
    public Guid Id { get; private set; }
    public string Nome { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string CPF { get; private set; } = string.Empty;
    public string? Telefone { get; private set; }
    public DateTime DataCadastro { get; private set; }
    public bool Ativo { get; private set; }

    private Cliente() { } 

    public Cliente(
        string nome,
        string email,
        string cpf,
        string? telefone = null)
    {
        Id = Guid.NewGuid();
        Nome = ValidarTexto(nome, nameof(nome));
        Email = ValidarTexto(email, nameof(email));
        CPF = ValidarTexto(cpf, nameof(cpf));
        Telefone = telefone;
        DataCadastro = DateTime.UtcNow;
        Ativo = true;
    }

    public void AtualizarDados(
        string nome,
        string email,
        string cpf,
        string? telefone)
    {
        Nome = ValidarTexto(nome, nameof(nome));
        Email = ValidarTexto(email, nameof(email));
        CPF = ValidarTexto(cpf, nameof(cpf));
        Telefone = telefone;
    }

    public void Desativar()
    {
        Ativo = false;
    }

    private static string ValidarTexto(string valor, string campo)
    {
        if (string.IsNullOrWhiteSpace(valor))
            throw new ArgumentException(
                $"{campo} é obrigatório.");

        return valor.Trim();
    }
}
