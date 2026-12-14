using ApiLojaParceiros.Aplicacao.DTOs.Produtos;
using ApiLojaParceiros.Aplicacao.Features.Produtos.Comandos;
using ApiLojaParceiros.Aplicacao.Features.Produtos.Consultas;
using ApiLojaParceiros.Aplicacao.Idempotencia;
using Microsoft.AspNetCore.Mvc;

namespace ApiLojaParceiros.API.Controllers;

[ApiController]
[Route("api/produtos")]
public class ProdutosController : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Criar(
        [FromBody] CriarProdutoDTO dados,
        [FromHeader(Name = CabecalhosIdempotencia.IdempotencyKey)] string? chaveIdempotencia,
        [FromServices] CriarProdutoHandler handler,
        CancellationToken cancellationToken)
    {
        var resultado = await handler.Handle(
            new CriarProdutoCommand(dados, chaveIdempotencia),
            cancellationToken);

        return CreatedAtAction(
            nameof(ObterPorId),
            new { id = resultado.Id },
            resultado);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Atualizar(
        Guid id,
        [FromBody] AtualizarProdutoDTO dados,
        [FromServices] AtualizarProdutoHandler handler,
        CancellationToken cancellationToken)
    {
        await handler.Handle(
            new AtualizarProdutoCommand(id, dados),
            cancellationToken);

        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Desativar(
        Guid id,
        [FromServices] DesativarProdutoHandler handler,
        CancellationToken cancellationToken)
    {
        await handler.Handle(
            new DesativarProdutoCommand(id),
            cancellationToken);

        return NoContent();
    }

    [HttpGet]
    public async Task<IActionResult> Listar(
        [FromServices] ListarProdutosHandler handler,
        CancellationToken cancellationToken)
    {
        var resultado = await handler.Handle(
            new ListarProdutosQuery(),
            cancellationToken);

        return Ok(resultado);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> ObterPorId(
        Guid id,
        [FromServices] ObterProdutoPorIdHandler handler,
        CancellationToken cancellationToken)
    {
        var resultado = await handler.Handle(
            new ObterProdutoPorIdQuery(id),
            cancellationToken);

        if (resultado is null)
            return NotFound();

        return Ok(resultado);
    }

    [HttpGet("buscar")]
    public async Task<IActionResult> BuscarPorNome(
        [FromQuery] string nome,
        [FromServices] BuscarProdutoPorNomeHandler handler,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(nome))
            return BadRequest("Informe o nome para a busca.");

        var resultado = await handler.Handle(
            new BuscarProdutoPorNomeQuery(nome),
            cancellationToken);

        return Ok(resultado);
    }

    [HttpGet("contagem")]
    public async Task<IActionResult> Contar(
        [FromServices] ContarProdutosHandler handler,
        CancellationToken cancellationToken)
    {
        var resultado = await handler.Handle(
            new ContarProdutosQuery(),
            cancellationToken);

        return Ok(new { total = resultado });
    }
}