namespace Loja.Monolito;

public sealed record CriarPedidoRequest(string Sku, int Quantidade, decimal PrecoUnitario);
public sealed record PedidoCriadoResponse(Guid PedidoId, decimal Total);

public sealed class EstoqueService
{
    private readonly Dictionary<string, int> _saldo = new() { ["TECLADO"] = 10 };
    private readonly object _trava = new();

    public void Reservar(string sku, int quantidade)
    {
        lock (_trava)
        {
            if (!_saldo.TryGetValue(sku, out var atual) || atual < quantidade)
                throw new InvalidOperationException("Estoque insuficiente.");

            _saldo[sku] = atual - quantidade;
        }
    }

    public int Saldo(string sku)
    {
        lock (_trava) return _saldo.GetValueOrDefault(sku);
    }
}

public sealed class PagamentoService
{
    public void Cobrar(decimal valor)
    {
        if (valor <= 0)
            throw new InvalidOperationException("Valor inválido para cobrança.");
    }
}

public sealed class PedidoService(EstoqueService estoque, PagamentoService pagamento)
{
    // Tudo no mesmo processo: chamadas diretas, sem rede, sem serialização.
    public PedidoCriadoResponse Criar(CriarPedidoRequest request)
    {
        var total = request.Quantidade * request.PrecoUnitario;

        estoque.Reservar(request.Sku, request.Quantidade);
        pagamento.Cobrar(total);

        return new PedidoCriadoResponse(Guid.NewGuid(), total);
    }
}
