using Microsoft.AspNetCore.Mvc;

namespace Loja.Monolito;

[ApiController]
[Route("pedidos")]
public class PedidosController(PedidoService pedidos) : ControllerBase
{
    [HttpPost]
    public IActionResult Criar(CriarPedidoRequest request)
    {
        try
        {
            var resposta = pedidos.Criar(request);
            return Created($"/pedidos/{resposta.PedidoId}", resposta);
        }
        catch (InvalidOperationException ex)
        {
            return UnprocessableEntity(new { erro = ex.Message });
        }
    }
}
