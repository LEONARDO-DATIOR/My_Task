using MyTask.Application.DTOs;
using MyTask.Application.Services;
using MyTask.Domain.Interfaces;

public class TarefaService : ITarefaService
{
    private readonly ITarefaRepository _repository;
    
    public TarefaService(ITarefaRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<TarefaResponse>> ObterTodasAsync()
    {
        var tarefas = await _repository.ObterTodasAsync();
        return tarefas.Select(tarefa => new TarefaResponse(tarefa.Id, tarefa.Nome, tarefa.Descricao));
    }
}