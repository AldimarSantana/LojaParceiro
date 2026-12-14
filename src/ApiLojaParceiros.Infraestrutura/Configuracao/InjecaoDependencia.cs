using ApiLojaParceiros.Aplicacao.Contratos.Idempotencia;
using ApiLojaParceiros.Aplicacao.Contratos.Persistencia;
using ApiLojaParceiros.Aplicacao.Idempotencia;
using ApiLojaParceiros.Aplicacao.Features.Clientes.Comandos;
using ApiLojaParceiros.Aplicacao.Features.Clientes.Consultas;
using ApiLojaParceiros.Aplicacao.Features.Pedidos.Comandos;
using ApiLojaParceiros.Aplicacao.Features.Pedidos.Consultas;
using ApiLojaParceiros.Aplicacao.Features.Produtos.Comandos;
using ApiLojaParceiros.Aplicacao.Features.Produtos.Consultas;
using ApiLojaParceiros.Dominio.Fabricas;
using ApiLojaParceiros.Infraestrutura.Persistencia;
using ApiLojaParceiros.Infraestrutura.Persistencia.Contexto;
using ApiLojaParceiros.Infraestrutura.Persistencia.Decoradores;
using ApiLojaParceiros.Infraestrutura.Persistencia.Repositorios;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace ApiLojaParceiros.Infraestrutura.Configuracao;

public static class InjecaoDependencia
{
    public static IServiceCollection AdicionarInfraestrutura(
        this IServiceCollection services)
    {
        services.AddDbContext<LojaDbContext>(options =>
        {
            options.UseInMemoryDatabase("ApiLojaParceirosDb");
        });

        services.AddScoped<IUnidadeDeTrabalho, UnidadeDeTrabalho>();
        services.AddScoped<IRepositorioIdempotencia, RepositorioIdempotencia>();
        services.AddScoped<IServicoIdempotencia, ServicoIdempotencia>();

        // Repositórios concretos
        services.AddScoped<RepositorioCliente>();
        services.AddScoped<RepositorioProduto>();
        services.AddScoped<RepositorioPedido>();

        // Repositórios com Decorator
        services.AddScoped<IRepositorioCliente>(provider =>
            new RepositorioClienteDecorator(
                provider.GetRequiredService<RepositorioCliente>(),
                provider.GetRequiredService<ILogger<RepositorioClienteDecorator>>()));

        services.AddScoped<IRepositorioProduto>(provider =>
            new RepositorioProdutoDecorator(
                provider.GetRequiredService<RepositorioProduto>(),
                provider.GetRequiredService<ILogger<RepositorioProdutoDecorator>>()));

        services.AddScoped<IRepositorioPedido>(provider =>
            new RepositorioPedidoDecorator(
                provider.GetRequiredService<RepositorioPedido>(),
                provider.GetRequiredService<ILogger<RepositorioPedidoDecorator>>()));


        // Fabricas
        services.AddScoped<FabricaPedido, FabricaPedidoPadrao>();

        // Commands
        services.AddScoped<CriarClienteHandler>();
        services.AddScoped<AtualizarClienteHandler>();
        services.AddScoped<DesativarClienteHandler>();

        services.AddScoped<CriarProdutoHandler>();
        services.AddScoped<AtualizarProdutoHandler>();
        services.AddScoped<DesativarProdutoHandler>();

        services.AddScoped<CriarPedidoHandler>();
        services.AddScoped<ConfirmarPedidoHandler>();
        services.AddScoped<EnviarPedidoHandler>();
        services.AddScoped<EntregarPedidoHandler>();
        services.AddScoped<CancelarPedidoHandler>();


        // Queries
        services.AddScoped<ObterClientePorIdHandler>();
        services.AddScoped<ListarClientesHandler>();
        services.AddScoped<BuscarClientePorNomeHandler>();
        services.AddScoped<ContarClientesHandler>();

        services.AddScoped<ObterProdutoPorIdHandler>();
        services.AddScoped<ListarProdutosHandler>();
        services.AddScoped<BuscarProdutoPorNomeHandler>();
        services.AddScoped<ContarProdutosHandler>();

        services.AddScoped<ObterPedidoPorIdHandler>();
        services.AddScoped<ListarPedidosHandler>();

        return services;
    }
}