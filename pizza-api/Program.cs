using pizza_api.Repositories;
using pizza_api.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<PizzaRepository>();
builder.Services.AddControllers();

var app = builder.Build();

app.MapGet("/", () => Results.Redirect("/api/pizzas"));
app.MapControllers();

app.Run();
