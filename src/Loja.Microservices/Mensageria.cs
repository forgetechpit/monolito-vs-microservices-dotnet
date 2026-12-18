using System.Threading.Channels;

namespace Loja.Microservices;

// Contrato do evento: é o que os dois serviços combinam entre si.
public sealed record PedidoCriado(Guid EventoId, Guid PedidoId, string Sku, int Quantidade);

public interface IEventBus
{
    ValueTask PublicarAsync(PedidoCriado evento, CancellationToken ct);
    IAsyncEnumerable<PedidoCriado> ConsumirAsync(CancellationToken ct);
}

// Substitui o broker (RabbitMQ, Kafka, Azure Service Bus) só para o exemplo rodar sem infraestrutura.
public sealed class EventBusEmMemoria : IEventBus
{
    private readonly Channel<PedidoCriado> _canal = Channel.CreateUnbounded<PedidoCriado>();

    public ValueTask PublicarAsync(PedidoCriado evento, CancellationToken ct) =>
        _canal.Writer.WriteAsync(evento, ct);

    public IAsyncEnumerable<PedidoCriado> ConsumirAsync(CancellationToken ct) =>
        _canal.Reader.ReadAllAsync(ct);
}
