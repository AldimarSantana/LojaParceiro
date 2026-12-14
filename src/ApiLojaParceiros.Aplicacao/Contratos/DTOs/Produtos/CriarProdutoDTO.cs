using System.ComponentModel.DataAnnotations;

namespace ApiLojaParceiros.Aplicacao.DTOs.Produtos;

public record CriarProdutoDTO(
    [param: Required]
    [param: StringLength(150, MinimumLength = 3)]
    string Nome,

    [param: StringLength(500)]
    string Descricao,

    [param: Range(0.01, 999999999)]
    decimal Preco,

    [param: Range(0, int.MaxValue)]
    int Estoque
);