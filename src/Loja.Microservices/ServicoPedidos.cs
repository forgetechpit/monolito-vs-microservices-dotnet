namespace Loja.Microservices;

// Serviço A: aceita o pedido e publica o evento. Não sabe quem consome.
public sealed class ServicoPedidos(IEventBus bus)
{
    public async Task<Guid> CriarAsync(string sku, int quantidade, CancellationToken ct)
    {
        var pedidoId = Guid.NewGuid();

        await bus.PublicarAsync(new PedidoCriado(Guid.NewGuid(), pedidoId, sku, quantidade), ct);

        return pedidoId; // a API responde 202 Accepted: o estoque ainda vai processar
    }
}
