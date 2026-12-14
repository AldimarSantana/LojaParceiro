
using ApiLojaParceiros.Aplicacao.Contratos.Idempotencia;
using ApiLojaParceiros.Aplicacao.Contratos.Persistencia;
using ApiLojaParceiros.Aplicacao.DTOs.Pedidos;
using ApiLojaParceiros.Aplicacao.Features.Pedidos.Comandos;
using ApiLojaParceiros.Dominio.Entidades;
using ApiLojaParceiros.Dominio.Excecoes;
using ApiLojaParceiros.Dominio.Fabricas;
using Moq;

namespace ApiLojaParceiros.TestesUnitarios.Features.Pedidos;

public class HandlersPedidosTestes
{
    private static Cliente CriarCliente()
        => new(
            "João da Silva",
            "joao@email.com",
            "52998224725",
            "11999999999");

    private static Produto CriarProduto(int estoque = 10)
        => new("Notebook", "Notebook para testes", 3500m, estoque);

    private static Pedido CriarPedido(
        Cliente cliente,
        Produto produto,
        int quantidade = 2)
    {
        var pedido = new Pedido(cliente.Id);
        pedido.AdicionarItem(produto, quantidade);
        return pedido;
    }

    // -------------------------
    // CRIAR PEDIDO
    // -------------------------

    [Fact]
    public async Task CriarPedido_ClienteEProdutoValidos_DeveCriarPedido()
    {
        var cliente = CriarCliente();
        var produto = CriarProduto();

        var clientes = new Mock<IRepositorioCliente>();
        var produtos = new Mock<IRepositorioProduto>();
        var pedidos = new Mock<IRepositorioPedido>();
        var unidadeDeTrabalho = new Mock<IUnidadeDeTrabalho>();

        clientes.Setup(x => x.ObterPorIdAsync(
                cliente.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(cliente);

        produtos.Setup(x => x.ObterPorIdAsync(
                produto.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(produto);

        unidadeDeTrabalho.Setup(x => x.SalvarAlteracoesAsync(
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        var handler = new CriarPedidoHandler(
            clientes.Object,
            produtos.Object,
            pedidos.Object,
            unidadeDeTrabalho.Object,
            new FabricaPedidoPadrao(),
            CriarServicoIdempotenciaSemReplay());

        var command = new CriarPedidoCommand(
            new CriarPedidoDTO(
                cliente.Id,
                new List<ItemPedidoDTO>
                {
                    new(produto.Id, 2)
                }));

        var resultado = await handler.Handle(command);

        Assert.NotEqual(Guid.Empty, resultado.Id);
        Assert.Equal(cliente.Id, resultado.ClienteId);
        Assert.Equal(7000m, resultado.ValorTotal);
        Assert.Equal("Pendente", resultado.Status);
        Assert.Single(resultado.Itens);
        Assert.Equal(2, resultado.Itens[0].Quantidade);
        Assert.Equal(3500m, resultado.Itens[0].PrecoUnitario);

        // A criação não deve baixar o estoque.
        Assert.Equal(10, produto.Estoque);

        pedidos.Verify(x => x.Adicionar(
            It.IsAny<Pedido>()), Times.Once);

        unidadeDeTrabalho.Verify(x => x.SalvarAlteracoesAsync(
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CriarPedido_ClienteNaoEncontrado_DeveLancarExcecao()
    {
        var clientes = new Mock<IRepositorioCliente>();
        var produtos = new Mock<IRepositorioProduto>();
        var pedidos = new Mock<IRepositorioPedido>();
        var unidadeDeTrabalho = new Mock<IUnidadeDeTrabalho>();

        var clienteId = Guid.NewGuid();

        clientes.Setup(x => x.ObterPorIdAsync(
                clienteId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Cliente?)null);

        var handler = new CriarPedidoHandler(
            clientes.Object,
            produtos.Object,
            pedidos.Object,
            unidadeDeTrabalho.Object,
            new FabricaPedidoPadrao(),
            CriarServicoIdempotenciaSemReplay());

        var command = new CriarPedidoCommand(
            new CriarPedidoDTO(clienteId, new List<ItemPedidoDTO>
            {
                new(Guid.NewGuid(), 1)
            }));

        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => handler.Handle(command));

        pedidos.Verify(x => x.Adicionar(
            It.IsAny<Pedido>()), Times.Never);
    }

    [Fact]
    public async Task CriarPedido_ProdutoNaoEncontrado_DeveLancarExcecao()
    {
        var cliente = CriarCliente();
        var produtoId = Guid.NewGuid();

        var clientes = new Mock<IRepositorioCliente>();
        var produtos = new Mock<IRepositorioProduto>();
        var pedidos = new Mock<IRepositorioPedido>();
        var unidadeDeTrabalho = new Mock<IUnidadeDeTrabalho>();

        clientes.Setup(x => x.ObterPorIdAsync(
                cliente.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(cliente);

        produtos.Setup(x => x.ObterPorIdAsync(
                produtoId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Produto?)null);

        var handler = new CriarPedidoHandler(
            clientes.Object,
            produtos.Object,
            pedidos.Object,
            unidadeDeTrabalho.Object,
            new FabricaPedidoPadrao(),
            CriarServicoIdempotenciaSemReplay());

        var command = new CriarPedidoCommand(
            new CriarPedidoDTO(cliente.Id, new List<ItemPedidoDTO>
            {
                new(produtoId, 1)
            }));

        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => handler.Handle(command));

        pedidos.Verify(x => x.Adicionar(
            It.IsAny<Pedido>()), Times.Never);
    }

    [Fact]
    public async Task CriarPedido_ComChaveJaProcessada_DeveRetornarResultadoPersistido()
    {
        var pedidoExistente = new PedidoDTO(
            Guid.NewGuid(),
            Guid.NewGuid(),
            DateTime.UtcNow,
            3500m,
            "Pendente",
            new List<ItemPedidoRetornoDTO>
            {
                new(Guid.NewGuid(), 1, 3500m, 3500m)
            });

        var clientes = new Mock<IRepositorioCliente>();
        var produtos = new Mock<IRepositorioProduto>();
        var pedidos = new Mock<IRepositorioPedido>();
        var unidadeDeTrabalho = new Mock<IUnidadeDeTrabalho>();
        var idempotencia = new Mock<IServicoIdempotencia>();

        idempotencia
            .Setup(s => s.TentarObterResultadoAsync<PedidoDTO>(
                It.IsAny<string>(),
                "chave-pedido",
                It.IsAny<object>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(pedidoExistente);

        var handler = new CriarPedidoHandler(
            clientes.Object,
            produtos.Object,
            pedidos.Object,
            unidadeDeTrabalho.Object,
            new FabricaPedidoPadrao(),
            idempotencia.Object);

        var resultado = await handler.Handle(
            new CriarPedidoCommand(
                new CriarPedidoDTO(Guid.NewGuid(), new List<ItemPedidoDTO>
                {
                    new(Guid.NewGuid(), 1)
                }),
                "chave-pedido"));

        Assert.Equal(pedidoExistente.Id, resultado.Id);

        pedidos.Verify(x => x.Adicionar(It.IsAny<Pedido>()), Times.Never);
        clientes.Verify(
            x => x.ObterPorIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
            Times.Never);
        unidadeDeTrabalho.Verify(
            x => x.SalvarAlteracoesAsync(It.IsAny<CancellationToken>()),
            Times.Never);
    }

    private static IServicoIdempotencia CriarServicoIdempotenciaSemReplay()
    {
        var idempotencia = new Mock<IServicoIdempotencia>();

        idempotencia
            .Setup(s => s.TentarObterResultadoAsync<PedidoDTO>(
                It.IsAny<string>(),
                It.IsAny<string?>(),
                It.IsAny<object>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((PedidoDTO?)null);

        return idempotencia.Object;
    }

    // -------------------------
    // CONFIRMAR PEDIDO
    // -------------------------

    [Fact]
    public async Task ConfirmarPedido_ComEstoqueDisponivel_DeveBaixarEstoque()
    {
        var cliente = CriarCliente();
        var produto = CriarProduto(10);
        var pedido = CriarPedido(cliente, produto, 2);

        var pedidos = new Mock<IRepositorioPedido>();
        var produtos = new Mock<IRepositorioProduto>();
        var unidadeDeTrabalho = new Mock<IUnidadeDeTrabalho>();

        pedidos.Setup(x => x.ObterPorIdComItensAsync(
                pedido.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(pedido);

        produtos.Setup(x => x.ObterPorIdAsync(
                produto.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(produto);

        unidadeDeTrabalho.Setup(x => x.SalvarAlteracoesAsync(
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        var handler = new ConfirmarPedidoHandler(
            pedidos.Object,
            produtos.Object,
            unidadeDeTrabalho.Object);

        await handler.Handle(new ConfirmarPedidoCommand(pedido.Id));

        Assert.Equal(8, produto.Estoque);
        Assert.Equal("Confirmado", pedido.Status.ToString());

        produtos.Verify(x => x.Atualizar(
            produto), Times.Once);

        pedidos.Verify(x => x.Atualizar(
            pedido), Times.Once);

        unidadeDeTrabalho.Verify(x => x.SalvarAlteracoesAsync(
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ConfirmarPedido_PedidoNaoEncontrado_DeveLancarExcecao()
    {
        var pedidos = new Mock<IRepositorioPedido>();
        var produtos = new Mock<IRepositorioProduto>();
        var unidadeDeTrabalho = new Mock<IUnidadeDeTrabalho>();

        var pedidoId = Guid.NewGuid();

        pedidos.Setup(x => x.ObterPorIdComItensAsync(
                pedidoId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Pedido?)null);

        var handler = new ConfirmarPedidoHandler(
            pedidos.Object,
            produtos.Object,
            unidadeDeTrabalho.Object);

        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => handler.Handle(new ConfirmarPedidoCommand(pedidoId)));

        produtos.Verify(x => x.Atualizar(
            It.IsAny<Produto>()), Times.Never);

        unidadeDeTrabalho.Verify(x => x.SalvarAlteracoesAsync(
            It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task ConfirmarPedido_EstoqueInsuficiente_NaoDeveBaixarNenhumProduto()
    {
        var cliente = CriarCliente();

        var produtoDisponivel = CriarProduto(10);

        // Inicialmente possui estoque suficiente para criar o pedido.
        var produtoSemEstoque = new Produto(
            "Mouse",
            "Mouse para testes",
            100m,
            10);

        var pedido = new Pedido(cliente.Id);

        pedido.AdicionarItem(produtoDisponivel, 2);
        pedido.AdicionarItem(produtoSemEstoque, 3);

        // Simula uma venda concorrente que consumiu o estoque.
        produtoSemEstoque.BaixarEstoque(10);

        var pedidos = new Mock<IRepositorioPedido>();
        var produtos = new Mock<IRepositorioProduto>();
        var unidadeDeTrabalho = new Mock<IUnidadeDeTrabalho>();

        pedidos.Setup(x => x.ObterPorIdComItensAsync(
                pedido.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(pedido);

        produtos.Setup(x => x.ObterPorIdAsync(
                produtoDisponivel.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(produtoDisponivel);

        produtos.Setup(x => x.ObterPorIdAsync(
                produtoSemEstoque.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(produtoSemEstoque);

        var handler = new ConfirmarPedidoHandler(
            pedidos.Object,
            produtos.Object,
            unidadeDeTrabalho.Object);

        await Assert.ThrowsAsync<ConflitoOperacaoException>(
            () => handler.Handle(new ConfirmarPedidoCommand(pedido.Id)));

        // Nenhum produto pode ter seu estoque alterado pelo handler.
        Assert.Equal(10, produtoDisponivel.Estoque);
        Assert.Equal(0, produtoSemEstoque.Estoque);

        Assert.Equal("Pendente", pedido.Status.ToString());

        produtos.Verify(x => x.Atualizar(
            It.IsAny<Produto>()), Times.Never);

        unidadeDeTrabalho.Verify(x => x.SalvarAlteracoesAsync(
            It.IsAny<CancellationToken>()), Times.Never);
    }


    // -------------------------
    // ENVIAR PEDIDO
    // -------------------------

    [Fact]
    public async Task EnviarPedido_PedidoConfirmado_DeveEnviar()
    {
        var pedido = CriarPedido(CriarCliente(), CriarProduto());

        pedido.Confirmar();

        var pedidos = new Mock<IRepositorioPedido>();
        var unidadeDeTrabalho = new Mock<IUnidadeDeTrabalho>();

        pedidos.Setup(x => x.ObterPorIdAsync(
                pedido.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(pedido);

        unidadeDeTrabalho.Setup(x => x.SalvarAlteracoesAsync(
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        var handler = new EnviarPedidoHandler(pedidos.Object, unidadeDeTrabalho.Object);

        await handler.Handle(new EnviarPedidoCommand(pedido.Id));

        Assert.Equal("Enviado", pedido.Status.ToString());

        pedidos.Verify(x => x.Atualizar(pedido), Times.Once);
        unidadeDeTrabalho.Verify(x => x.SalvarAlteracoesAsync(
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task EnviarPedido_PedidoNaoEncontrado_DeveLancarExcecao()
    {
        var pedidos = new Mock<IRepositorioPedido>();
        var unidadeDeTrabalho = new Mock<IUnidadeDeTrabalho>();
        var pedidoId = Guid.NewGuid();

        pedidos.Setup(x => x.ObterPorIdAsync(
                pedidoId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Pedido?)null);

        var handler = new EnviarPedidoHandler(pedidos.Object, unidadeDeTrabalho.Object);

        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => handler.Handle(new EnviarPedidoCommand(pedidoId)));

        pedidos.Verify(x => x.Atualizar(
            It.IsAny<Pedido>()), Times.Never);
    }

    // -------------------------
    // ENTREGAR PEDIDO
    // -------------------------

    [Fact]
    public async Task EntregarPedido_PedidoEnviado_DeveEntregar()
    {
        var pedido = CriarPedido(CriarCliente(), CriarProduto());

        pedido.Confirmar();
        pedido.Enviar();

        var pedidos = new Mock<IRepositorioPedido>();
        var unidadeDeTrabalho = new Mock<IUnidadeDeTrabalho>();

        pedidos.Setup(x => x.ObterPorIdAsync(
                pedido.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(pedido);

        unidadeDeTrabalho.Setup(x => x.SalvarAlteracoesAsync(
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        var handler = new EntregarPedidoHandler(pedidos.Object, unidadeDeTrabalho.Object);

        await handler.Handle(new EntregarPedidoCommand(pedido.Id));

        Assert.Equal("Entregue", pedido.Status.ToString());

        pedidos.Verify(x => x.Atualizar(pedido), Times.Once);
        unidadeDeTrabalho.Verify(x => x.SalvarAlteracoesAsync(
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task EntregarPedido_PedidoNaoEncontrado_DeveLancarExcecao()
    {
        var pedidos = new Mock<IRepositorioPedido>();
        var unidadeDeTrabalho = new Mock<IUnidadeDeTrabalho>();
        var pedidoId = Guid.NewGuid();

        pedidos.Setup(x => x.ObterPorIdAsync(
                pedidoId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Pedido?)null);

        var handler = new EntregarPedidoHandler(pedidos.Object, unidadeDeTrabalho.Object);

        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => handler.Handle(new EntregarPedidoCommand(pedidoId)));

        pedidos.Verify(x => x.Atualizar(
            It.IsAny<Pedido>()), Times.Never);
    }

    // -------------------------
    // CANCELAR PEDIDO
    // -------------------------

    [Fact]
    public async Task CancelarPedido_PedidoPendente_DeveCancelarSemAlterarEstoque()
    {
        var produto = CriarProduto(10);
        var pedido = CriarPedido(CriarCliente(), produto, 2);

        var pedidos = new Mock<IRepositorioPedido>();
        var produtos = new Mock<IRepositorioProduto>();
        var unidadeDeTrabalho = new Mock<IUnidadeDeTrabalho>();

        pedidos.Setup(x => x.ObterPorIdComItensAsync(
                pedido.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(pedido);

        unidadeDeTrabalho.Setup(x => x.SalvarAlteracoesAsync(
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        var handler = new CancelarPedidoHandler(
            pedidos.Object, produtos.Object, unidadeDeTrabalho.Object);

        await handler.Handle(new CancelarPedidoCommand(pedido.Id));

        Assert.Equal("Cancelado", pedido.Status.ToString());
        Assert.Equal(10, produto.Estoque);

        produtos.Verify(x => x.ObterPorIdAsync(
            It.IsAny<Guid>(), It.IsAny<CancellationToken>()), Times.Never);

        unidadeDeTrabalho.Verify(x => x.SalvarAlteracoesAsync(
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CancelarPedido_PedidoConfirmado_DeveDevolverEstoque()
    {
        var produto = CriarProduto(10);
        var pedido = CriarPedido(CriarCliente(), produto, 2);

        // Simula a confirmação e a baixa que já ocorreu no estoque.
        pedido.Confirmar();
        produto.BaixarEstoque(2);

        var pedidos = new Mock<IRepositorioPedido>();
        var produtos = new Mock<IRepositorioProduto>();
        var unidadeDeTrabalho = new Mock<IUnidadeDeTrabalho>();

        pedidos.Setup(x => x.ObterPorIdComItensAsync(
                pedido.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(pedido);

        produtos.Setup(x => x.ObterPorIdAsync(
                produto.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(produto);

        unidadeDeTrabalho.Setup(x => x.SalvarAlteracoesAsync(
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        var handler = new CancelarPedidoHandler(
            pedidos.Object, produtos.Object, unidadeDeTrabalho.Object);

        await handler.Handle(new CancelarPedidoCommand(pedido.Id));

        Assert.Equal("Cancelado", pedido.Status.ToString());
        Assert.Equal(10, produto.Estoque);

        produtos.Verify(x => x.Atualizar(produto), Times.Once);
        pedidos.Verify(x => x.Atualizar(pedido), Times.Once);
        unidadeDeTrabalho.Verify(x => x.SalvarAlteracoesAsync(
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CancelarPedido_PedidoEnviado_DeveRejeitarCancelamento()
    {
        var produto = CriarProduto();
        var pedido = CriarPedido(CriarCliente(), produto);

        pedido.Confirmar();
        pedido.Enviar();

        var pedidos = new Mock<IRepositorioPedido>();
        var produtos = new Mock<IRepositorioProduto>();
        var unidadeDeTrabalho = new Mock<IUnidadeDeTrabalho>();

        pedidos.Setup(x => x.ObterPorIdComItensAsync(
                pedido.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(pedido);

        var handler = new CancelarPedidoHandler(
            pedidos.Object, produtos.Object, unidadeDeTrabalho.Object);

        await Assert.ThrowsAsync<ConflitoOperacaoException>(
            () => handler.Handle(new CancelarPedidoCommand(pedido.Id)));

        Assert.Equal("Enviado", pedido.Status.ToString());

        unidadeDeTrabalho.Verify(x => x.SalvarAlteracoesAsync(
            It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task CancelarPedido_PedidoEntregue_DeveRejeitarCancelamento()
    {
        var produto = CriarProduto();
        var pedido = CriarPedido(CriarCliente(), produto);

        pedido.Confirmar();
        pedido.Enviar();
        pedido.Entregar();

        var pedidos = new Mock<IRepositorioPedido>();
        var produtos = new Mock<IRepositorioProduto>();
        var unidadeDeTrabalho = new Mock<IUnidadeDeTrabalho>();

        pedidos.Setup(x => x.ObterPorIdComItensAsync(
                pedido.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(pedido);

        var handler = new CancelarPedidoHandler(
            pedidos.Object, produtos.Object, unidadeDeTrabalho.Object);

        await Assert.ThrowsAsync<ConflitoOperacaoException>(
            () => handler.Handle(new CancelarPedidoCommand(pedido.Id)));

        Assert.Equal("Entregue", pedido.Status.ToString());

        unidadeDeTrabalho.Verify(x => x.SalvarAlteracoesAsync(
            It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task CancelarPedido_PedidoJaCancelado_DeveRejeitarNovaOperacao()
    {
        var pedido = CriarPedido(CriarCliente(), CriarProduto());
        pedido.Cancelar();

        var pedidos = new Mock<IRepositorioPedido>();
        var produtos = new Mock<IRepositorioProduto>();
        var unidadeDeTrabalho = new Mock<IUnidadeDeTrabalho>();

        pedidos.Setup(x => x.ObterPorIdComItensAsync(
                pedido.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(pedido);

        var handler = new CancelarPedidoHandler(
            pedidos.Object, produtos.Object, unidadeDeTrabalho.Object);

        await Assert.ThrowsAsync<ConflitoOperacaoException>(
            () => handler.Handle(new CancelarPedidoCommand(pedido.Id)));

        unidadeDeTrabalho.Verify(x => x.SalvarAlteracoesAsync(
            It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task CancelarPedido_ProdutoNaoEncontrado_NaoDeveCancelarNemSalvar()
    {
        var produto = CriarProduto();
        var pedido = CriarPedido(CriarCliente(), produto);

        pedido.Confirmar();
        produto.BaixarEstoque(2);

        var pedidos = new Mock<IRepositorioPedido>();
        var produtos = new Mock<IRepositorioProduto>();
        var unidadeDeTrabalho = new Mock<IUnidadeDeTrabalho>();

        pedidos.Setup(x => x.ObterPorIdComItensAsync(
                pedido.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(pedido);

        produtos.Setup(x => x.ObterPorIdAsync(
                produto.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Produto?)null);

        var handler = new CancelarPedidoHandler(
            pedidos.Object, produtos.Object, unidadeDeTrabalho.Object);

        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => handler.Handle(new CancelarPedidoCommand(pedido.Id)));

        Assert.Equal("Confirmado", pedido.Status.ToString());
        Assert.Equal(8, produto.Estoque);

        unidadeDeTrabalho.Verify(x => x.SalvarAlteracoesAsync(
            It.IsAny<CancellationToken>()), Times.Never);

        produtos.Verify(x => x.Atualizar(
            It.IsAny<Produto>()), Times.Never);
    }

    [Fact]
    public async Task CancelarPedido_PedidoNaoEncontrado_DeveLancarExcecao()
    {
        var pedidos = new Mock<IRepositorioPedido>();
        var unidadeDeTrabalho = new Mock<IUnidadeDeTrabalho>();
        var produtos = new Mock<IRepositorioProduto>();
        var pedidoId = Guid.NewGuid();

        pedidos.Setup(x => x.ObterPorIdComItensAsync(
                pedidoId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Pedido?)null);

        var handler = new CancelarPedidoHandler(
            pedidos.Object, produtos.Object, unidadeDeTrabalho.Object);

        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => handler.Handle(new CancelarPedidoCommand(pedidoId)));

        pedidos.Verify(x => x.Atualizar(
            It.IsAny<Pedido>()), Times.Never);

        unidadeDeTrabalho.Verify(x => x.SalvarAlteracoesAsync(
            It.IsAny<CancellationToken>()), Times.Never);
    }

}
