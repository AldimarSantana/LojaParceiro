using ApiLojaParceiros.Aplicacao.DTOs.Pedidos;
using ApiLojaParceiros.Aplicacao.Features.Pedidos.Comandos;
using ApiLojaParceiros.Aplicacao.Features.Pedidos.Consultas;
using ApiLojaParceiros.Aplicacao.Idempotencia;
using Microsoft.AspNetCore.Mvc;

namespace ApiLojaParceiros.API.Controllers;

[ApiController]
[Route("api/pedidos")]
public class PedidosController : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Criar(
        [FromBody] CriarPedidoDTO dados,
        [FromHeader(Name = CabecalhosIdempotencia.IdempotencyKey)] string? chaveIdempotencia,
        [FromServices] CriarPedidoHandler handler,
        CancellationToken cancellationToken)
    {
        var resultado = await handler.Handle(
            new CriarPedidoCommand(dados, chaveIdempotencia),
            cancellationToken);

        return CreatedAtAction(
            nameof(ObterPorId),
            new { id = resultado.Id },
            resultado);
    }

    [HttpGet]
    public async Task<IActionResult> Listar(
        [FromServices] ListarPedidosHandler handler,
        CancellationToken cancellationToken)
    {
        var resultado = await handler.Handle(
            new ListarPedidosQuery(),
            cancellationToken);

        return Ok(resultado);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> ObterPorId(
        Guid id,
        [FromServices] ObterPedidoPorIdHandler handler,
        CancellationToken cancellationToken)
    {
        var resultado = await handler.Handle(
            new ObterPedidoPorIdQuery(id),
            cancellationToken);

        if (resultado is null)
            return NotFound();

        return Ok(resultado);
    }

    [HttpPatch("{id:guid}/confirmar")]
    public async Task<IActionResult> Confirmar(
        Guid id,
        [FromServices] ConfirmarPedidoHandler handler,
        CancellationToken cancellationToken)
    {
        await handler.Handle(
            new ConfirmarPedidoCommand(id),
            cancellationToken);

        return NoContent();
    }

    [HttpPatch("{id:guid}/enviar")]
    public async Task<IActionResult> Enviar(
        Guid id,
        [FromServices] EnviarPedidoHandler handler,
        CancellationToken cancellationToken)
    {
        await handler.Handle(
            new EnviarPedidoCommand(id),
            cancellationToken);

        return NoContent();
    }

    [HttpPatch("{id:guid}/entregar")]
    public async Task<IActionResult> Entregar(
        Guid id,
        [FromServices] EntregarPedidoHandler handler,
        CancellationToken cancellationToken)
    {
        await handler.Handle(
            new EntregarPedidoCommand(id),
            cancellationToken);

        return NoContent();
    }

    [HttpPatch("{id:guid}/cancelar")]
    public async Task<IActionResult> Cancelar(
        Guid id,
        [FromServices] CancelarPedidoHandler handler,
        CancellationToken cancellationToken)
    {
        await handler.Handle(
            new CancelarPedidoCommand(id),
            cancellationToken);

        return NoContent();
    }
}