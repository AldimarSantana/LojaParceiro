using ApiLojaParceiros.Aplicacao.DTOs.Clientes;

namespace ApiLojaParceiros.Aplicacao.Features.Clientes.Comandos;

public record CriarClienteCommand(
    CriarClienteDTO Dados,
    string? ChaveIdempotencia = null);