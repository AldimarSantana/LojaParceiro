using ApiLojaParceiros.Aplicacao.DTOs.Produtos;

namespace ApiLojaParceiros.Aplicacao.Features.Produtos.Comandos;

public record AtualizarProdutoCommand(
    Guid Id,
    AtualizarProdutoDTO Dados);