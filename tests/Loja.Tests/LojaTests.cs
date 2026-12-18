using Loja.Microservices;
using Loja.Monolito;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace Loja.Tests;

public class MonolitoTests
{
    private static (PedidosController Controller, EstoqueService Estoque) Criar()
    {
        var estoque = new EstoqueService();
        var service = new PedidoService(estoque, new PagamentoService());
        return (new PedidosController(service), estoque);
    }

    [Fact]
    public void Pedido_valido_reserva_estoque_e_responde_201_na_mesma_chamada()
    {
        var (controller, estoque) = Criar();

        var resultado = controller.Criar(new CriarPedidoRequest("TECLADO", 2, 150m));

        var created = Assert.IsType<CreatedResult>(resultado);
        var resposta = Assert.IsType<PedidoCriadoResponse>(created.Value);
        Assert.Equal(300m, resposta.Total);
        Assert.Equal(8, estoque.Saldo("TECLADO"));
    }

    [Fact]
    public void Estoque_insuficiente_vira_422_sem_efeito_colateral()
    {
        var (controller, estoque) = Criar();

        var resultado = controller.Criar(new CriarPedidoRequest("TECLADO", 99, 150m));

        Assert.IsType<UnprocessableEntityObjectResult>(resultado);
        Assert.Equal(10, estoque.Saldo("TECLADO"));
    }
}

public class MicroservicesTests
{
    [Fact]
    public async Task Evento_publicado_pelo_servico_A_e_consumido_pelo_servico_B()
    {
        var bus = new EventBusEmMemoria();
        var pedidos = new ServicoPedidos(bus);
        var estoque = new ServicoEstoque(bus);
        await estoque.StartAsync(CancellationToken.None);

        await pedidos.CriarAsync("TECLADO", 3, CancellationToken.None);

        // Comunicação assíncrona: o resultado aparece depois, não na mesma chamada.
        for (var i = 0; i < 50 && estoque.Saldo("TECLADO") == 10; i++)
            await Task.Delay(20);

        Assert.Equal(7, estoque.Saldo("TECLADO"));
        await estoque.StopAsync(CancellationToken.None);
    }

    [Fact]
    public void Mesmo_evento_entregue_duas_vezes_reserva_o_estoque_uma_vez()
    {
        var estoque = new ServicoEstoque(new EventBusEmMemoria());
        var evento = new PedidoCriado(Guid.NewGuid(), Guid.NewGuid(), "TECLADO", 4);

        estoque.Processar(evento);
        estoque.Processar(evento);

        Assert.Equal(6, estoque.Saldo("TECLADO"));
    }
}
