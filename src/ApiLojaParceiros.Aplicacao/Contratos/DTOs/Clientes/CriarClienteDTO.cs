using System.ComponentModel.DataAnnotations;

namespace ApiLojaParceiros.Aplicacao.DTOs.Clientes;

public record CriarClienteDTO(
    [param: Required(ErrorMessage = "O nome é obrigatório.")]
    [param: StringLength(150, MinimumLength = 3)]
    string Nome,

    [param: Required(ErrorMessage = "O e-mail é obrigatório.")]
    [param: EmailAddress(ErrorMessage = "E-mail inválido.")]
    string Email,

    [param: Required(ErrorMessage = "O CPF é obrigatório.")]
    [param: StringLength(11, MinimumLength = 11)]
    string CPF,

    [param: Required(ErrorMessage = "O telefone é obrigatório.")]
    [param: Phone(ErrorMessage = "Telefone inválido.")]
    string Telefone
);