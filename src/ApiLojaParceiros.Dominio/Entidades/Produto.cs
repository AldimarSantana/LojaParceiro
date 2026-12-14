
using ApiLojaParceiros.Dominio.Excecoes;

namespace ApiLojaParceiros.Dominio.Entidades;

public class Produto
{
    public Guid Id { get; private set; }
    public string Nome { get; private set; } = string.Empty;
    public string Descricao { get; private set; } = string.Empty;
    public decimal Preco { get; private set; }
    public int Estoque { get; private set; }
    public bool Ativo { get; private set; }
    public DateTime DataCadastro { get; private set; }

    private Produto() { } 

    public Produto(
        string nome,
        string descricao,
        decimal preco,
        int estoque)
    {
        Id = Guid.NewGuid();

        Nome = ValidarNome(nome);
        Descricao = descricao?.Trim() ?? string.Empty;

        AlterarPreco(preco);
        DefinirEstoque(estoque);

        Ativo = true;
        DataCadastro = DateTime.UtcNow;
    }

    public void AtualizarDados(
        string nome,
        string descricao,
        decimal preco)
    {
        Nome = ValidarNome(nome);
        Descricao = descricao?.Trim() ?? string.Empty;
        AlterarPreco(preco);
    }

    public void AlterarPreco(decimal preco)
    {
        if (preco <= 0)
            throw new ArgumentException(
                "O preço deve ser maior que zero.");

        Preco = preco;
    }

    public void DefinirEstoque(int estoque)
    {
        if (estoque < 0)
            throw new ArgumentException(
                "O estoque não pode ser negativo.");

        Estoque = estoque;
    }

    public void BaixarEstoque(int quantidade)
    {
        if (quantidade <= 0)
            throw new ArgumentException(
                "A quantidade deve ser maior que zero.");

        if (Estoque < quantidade)
            throw new ConflitoOperacaoException(
                $"Estoque insuficiente para o produto {Nome}.");

        Estoque -= quantidade;
    }

    public void ReporEstoque(int quantidade)
    {
        if (quantidade <= 0)
            throw new ArgumentException(
                "A quantidade deve ser maior que zero.");

        Estoque += quantidade;
    }

    public void Desativar()
    {
        Ativo = false;
    }

    private static string ValidarNome(string nome)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new ArgumentException(
                "O nome do produto é obrigatório.");

        return nome.Trim();
    }
}
