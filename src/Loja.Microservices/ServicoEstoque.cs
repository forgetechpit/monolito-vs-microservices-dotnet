using Microsoft.Extensions.Hosting;

namespace Loja.Microservices;

// Serviço B: consome o evento e reserva o estoque.
public sealed class ServicoEstoque(IEventBus bus) : BackgroundService
{
    private readonly Dictionary<string, int> _saldo = new() { ["TECLADO"] = 10 };
    private readonly HashSet<Guid> _eventosProcessados = [];
    private readonly object _trava = new();

    public int Saldo(string sku)
    {
        lock (_trava) return _saldo.GetValueOrDefault(sku);
    }

    // Idempotente: a entrega de mensagens costuma ser "pelo menos uma vez",
    // então o mesmo evento pode chegar duas vezes.
    public void Processar(PedidoCriado evento)
    {
        lock (_trava)
        {
            if (!_eventosProcessados.Add(evento.EventoId))
                return;

            var atual = _saldo.GetValueOrDefault(evento.Sku);
            if (atual >= evento.Quantidade)
                _saldo[evento.Sku] = atual - evento.Quantidade;
        }
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await foreach (var evento in bus.ConsumirAsync(stoppingToken))
            Processar(evento);
    }
}
