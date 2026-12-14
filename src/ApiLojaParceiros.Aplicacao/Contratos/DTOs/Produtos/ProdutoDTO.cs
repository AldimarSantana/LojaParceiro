namespace ApiLojaParceiros.Aplicacao.DTOs.Produtos;

public record ProdutoDTO(
    Guid Id,
    string Nome,
    string Descricao,
    decimal Preco,
    int Estoque,
    bool Ativo,
    DateTime DataCadastro
);