using ApiLojaParceiros.Aplicacao.DTOs.Pedidos;

namespace ApiLojaParceiros.Aplicacao.Features.Pedidos.Comandos;

public record CriarPedidoCommand(
    CriarPedidoDTO Dados,
    string? ChaveIdempotencia = null);