using ApiLojaParceiros.Aplicacao.DTOs.Produtos;

namespace ApiLojaParceiros.Aplicacao.Features.Produtos.Comandos;

public record CriarProdutoCommand(
    CriarProdutoDTO Dados,
    string? ChaveIdempotencia = null);