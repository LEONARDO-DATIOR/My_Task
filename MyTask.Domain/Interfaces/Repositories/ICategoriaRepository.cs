using MyTask.Domain.Entitys;

namespace MyTask.Domain.Interfaces;

public interface ICategoriaRepository
{
    Task<IEnumerable<Categoria>> ObterTodosAsync();
}