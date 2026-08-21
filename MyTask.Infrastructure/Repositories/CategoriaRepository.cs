using Microsoft.EntityFrameworkCore;
using MyTask.Domain.Interfaces.Repositories;
using MyTask.Infrastructure.Context;

namespace MyTask.Infrastructure.Repositories;

public class CategoriaRepository : ICategoriaRepository
{
    private readonly AppDbContext _context;

    public CategoriaRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Categoria>> ObterTodasAsync()
    {
        // Vai no "banco de dados" buscar a lista
        return await _context.Categorias.ToListAsync();
    }
}