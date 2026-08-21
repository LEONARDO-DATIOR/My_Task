using MyTask.Domain.Entitys;

namespace MyTask.Domain.Interfaces;

public interface ITarefaRepository
{
    Task<IEnumerable<Tarefa>> ObterTodasAsync();
}

