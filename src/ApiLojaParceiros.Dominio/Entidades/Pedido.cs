using ApiLojaParceiros.Dominio.Enumeradores;
using ApiLojaParceiros.Dominio.Excecoes;

namespace ApiLojaParceiros.Dominio.Entidades;

public class Pedido
{
    private readonly List<ItemPedido> _itens = [];

    public Guid Id { get; private set; }
    public Guid ClienteId { get; private set; }
    public DateTime DataPedido { get; private set; }

    public decimal ValorTotal =>
        _itens.Sum(item => item.Subtotal);

    public StatusPedido Status { get; private set; }

    public IReadOnlyCollection<ItemPedido> Itens =>
        _itens.AsReadOnly();

    private Pedido() { }

    public Pedido(Guid clienteId)
    {
        if (clienteId == Guid.Empty)
            throw new ArgumentException(
                "O cliente é obrigatório.");

        Id = Guid.NewGuid();
        ClienteId = clienteId;
        DataPedido = DateTime.UtcNow;
        Status = StatusPedido.Pendente;
    }

    public void AdicionarItem(Produto produto, int quantidade)
    {
        if (Status != StatusPedido.Pendente)
            throw new ConflitoOperacaoException(
                "Não é possível alterar um pedido que não esteja pendente.");

        if (produto is null)
            throw new ArgumentNullException(nameof(produto));

        if (!produto.Ativo)
            throw new ConflitoOperacaoException(
                "Não é possível adicionar um produto inativo.");

        if (quantidade <= 0)
            throw new ArgumentException(
                "A quantidade deve ser maior que zero.");

        if (produto.Estoque < quantidade)
            throw new ConflitoOperacaoException(
                $"Estoque insuficiente para o produto {produto.Nome}.");

        var item = new ItemPedido(
            Id,
            produto.Id,
            quantidade,
            produto.Preco);

        _itens.Add(item);
    }

    public void Confirmar()
    {
        if (Status != StatusPedido.Pendente)
            throw new ConflitoOperacaoException(
                "Somente pedidos pendentes podem ser confirmados.");

        if (_itens.Count == 0)
            throw new ConflitoOperacaoException(
                "O pedido precisa ter pelo menos um item.");

        Status = StatusPedido.Confirmado;
    }

    public void Enviar()
    {
        if (Status != StatusPedido.Confirmado)
            throw new ConflitoOperacaoException(
                "Somente pedidos confirmados podem ser enviados.");

        Status = StatusPedido.Enviado;
    }

    public void Entregar()
    {
        if (Status != StatusPedido.Enviado)
            throw new ConflitoOperacaoException(
                "Somente pedidos enviados podem ser entregues.");

        Status = StatusPedido.Entregue;
    }

    public void Cancelar()
    {
        if (Status == StatusPedido.Cancelado)
            throw new ConflitoOperacaoException(
                "O pedido já está cancelado.");

        if (Status == StatusPedido.Enviado ||
            Status == StatusPedido.Entregue)
            throw new ConflitoOperacaoException(
                "Não é possível cancelar um pedido enviado ou entregue.");

        if (Status != StatusPedido.Pendente &&
            Status != StatusPedido.Confirmado)
            throw new ConflitoOperacaoException(
                "Status inválido para cancelamento.");

        Status = StatusPedido.Cancelado;
    }
}
