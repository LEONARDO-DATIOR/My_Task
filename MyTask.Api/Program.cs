using Microsoft.EntityFrameworkCore;
using MyTask.Application.Services;
using MyTask.Domain.Interfaces.Repositories;
using MyTask.Domain.Interfaces;
using MyTask.Infrastructure.Context;
using MyTask.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

// 1. Configura o Banco de Dados em Memória
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseInMemoryDatabase("BancoFake"));

// 2. Injeção de Dependência da Infraestrutura e Aplicação
builder.Services.AddScoped<ITarefaRepository, TarefaRepository>();
builder.Services.AddScoped<ITarefaService, TarefaService>();

builder.Services.AddScoped<ICategoriaService, CategoriaService>();
builder.Services.AddScoped<ICategoriaRepository, CategoriaRepository>();

var app = builder.Build();

// 3. Garante que o banco em memória crie os dados falsos ao iniciar
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    context.Database.EnsureCreated(); 
}

app.MapControllers();
app.Run();