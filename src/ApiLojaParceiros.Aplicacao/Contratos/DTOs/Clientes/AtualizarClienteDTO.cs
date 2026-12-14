using System.ComponentModel.DataAnnotations;

namespace ApiLojaParceiros.Aplicacao.DTOs.Clientes;

public record AtualizarClienteDTO(
    [param: Required]
    [param: StringLength(150, MinimumLength = 3)]
    string Nome,

    [param: Required]
    [param: EmailAddress]
    [param: StringLength(150)]
    string Email,

    [param: Required]
    [param: RegularExpression(@"^\d{11}$")]
    string CPF,

    [param: StringLength(20)]
    string? Telefone
);