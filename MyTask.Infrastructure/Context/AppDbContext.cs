using Microsoft.EntityFrameworkCore;
using MyTask.Domain.Entitys;

namespace MyTask.Infrastructure.Context;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Tarefa> Tarefas { get; set; }
    public DbSet<Categoria> Categorias { get; set; }

    // Simulando dados que já existiriam no banco
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Categoria>().HasData(
            new Categoria { Id = 1, Nome = "Categoria 1", Nivel = 8 },
            new Categoria { Id = 2, Nome = "Categoria 2", Nivel = 4 }
        );
        
        modelBuilder.Entity<Tarefa>().HasData(
            new Tarefa { Id = 1, Nome = "Tarefa 1", Descricao = "Descrição da tarefa 1" },
            new Tarefa { Id = 2, Nome = "Tarefa 2", Descricao = "Descrição da tarefa 2" }
        );

    }
}