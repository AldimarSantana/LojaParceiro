namespace ApiLojaParceiros.Aplicacao.DTOs.Clientes;

public record ClienteDTO(
    Guid Id,
    string Nome,
    string Email,
    string CPF,
    string? Telefone,
    DateTime DataCadastro,
    bool Ativo
);