using Microsoft.EntityFrameworkCore;
using MyTask.Domain.Entitys;
using MyTask.Domain.Interfaces;
using MyTask.Infrastructure.Context;

namespace MyTask.Infrastructure.Repositories;

public class TarefaRepository : ITarefaRepository
{
    private readonly AppDbContext _context;

    public TarefaRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Tarefa>> ObterTodasAsync()
    {
        // Vai no "banco de dados" buscar a lista
        return await _context.Tarefas.ToListAsync();
    }
}