using ApiLojaParceiros.Aplicacao.DTOs.Clientes;
using ApiLojaParceiros.Aplicacao.Features.Clientes.Comandos;
using ApiLojaParceiros.Aplicacao.Features.Clientes.Consultas;
using ApiLojaParceiros.Aplicacao.Idempotencia;
using Microsoft.AspNetCore.Mvc;

namespace ApiLojaParceiros.API.Controllers;

[ApiController]
[Route("api/clientes")]
public class ClientesController : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Criar(
        [FromBody] CriarClienteDTO dados,
        [FromHeader(Name = CabecalhosIdempotencia.IdempotencyKey)] string? chaveIdempotencia,
        [FromServices] CriarClienteHandler handler,
        CancellationToken cancellationToken)
    {
        var resultado = await handler.Handle(
            new CriarClienteCommand(dados, chaveIdempotencia),
            cancellationToken);

        return CreatedAtAction(
            nameof(ObterPorId),
            new { id = resultado.Id },
            resultado);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Atualizar(
        Guid id,
        [FromBody] AtualizarClienteDTO dados,
        [FromServices] AtualizarClienteHandler handler,
        CancellationToken cancellationToken)
    {
        await handler.Handle(
            new AtualizarClienteCommand(id, dados),
            cancellationToken);

        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Desativar(
        Guid id,
        [FromServices] DesativarClienteHandler handler,
        CancellationToken cancellationToken)
    {
        await handler.Handle(
            new DesativarClienteCommand(id),
            cancellationToken);

        return NoContent();
    }

    [HttpGet]
    public async Task<IActionResult> Listar(
        [FromServices] ListarClientesHandler handler,
        CancellationToken cancellationToken)
    {
        var resultado = await handler.Handle(
            new ListarClientesQuery(),
            cancellationToken);

        return Ok(resultado);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> ObterPorId(
        Guid id,
        [FromServices] ObterClientePorIdHandler handler,
        CancellationToken cancellationToken)
    {
        var resultado = await handler.Handle(
            new ObterClientePorIdQuery(id),
            cancellationToken);

        if (resultado is null)
            return NotFound();

        return Ok(resultado);
    }

    [HttpGet("buscar")]
    public async Task<IActionResult> BuscarPorNome(
        [FromQuery] string nome,
        [FromServices] BuscarClientePorNomeHandler handler,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(nome))
            return BadRequest("Informe o nome para a busca.");

        var resultado = await handler.Handle(
            new BuscarClientePorNomeQuery(nome),
            cancellationToken);

        return Ok(resultado);
    }

    [HttpGet("contagem")]
    public async Task<IActionResult> Contar(
        [FromServices] ContarClientesHandler handler,
        CancellationToken cancellationToken)
    {
        var resultado = await handler.Handle(
            new ContarClientesQuery(),
            cancellationToken);

        return Ok(new { total = resultado });
    }
}