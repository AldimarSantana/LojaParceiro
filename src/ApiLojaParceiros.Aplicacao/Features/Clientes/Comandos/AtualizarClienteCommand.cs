using ApiLojaParceiros.Aplicacao.DTOs.Clientes;

namespace ApiLojaParceiros.Aplicacao.Features.Clientes.Comandos;

public record AtualizarClienteCommand(
    Guid Id,
    AtualizarClienteDTO Dados);