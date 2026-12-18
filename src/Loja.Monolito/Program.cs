using Loja.Monolito;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddSingleton<EstoqueService>();
builder.Services.AddSingleton<PagamentoService>();
builder.Services.AddScoped<PedidoService>();

var app = builder.Build();

app.MapControllers();
app.Run();
