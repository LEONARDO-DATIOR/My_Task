using MyTask.Application.DTOs;
using MyTask.Domain.Interfaces;

namespace MyTask.Application.UseCases;



public class ObterTarefasUseCase : IObterTarefasUseCase
{
    private readonly ITarefaRepository _repository;

    public ObterTarefasUseCase(ITarefaRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<TarefaResponse>> ExecutarAsync()
    {
        var tarefas = await _repository.ObterTodosAsync();

        // Converte a Entidade de Domínio para o DTO de Saída (JSON)
        return tarefas.Select(t => new TarefaResponse(
            t.Id,
            t.Nome,
            t.Descricao
        ));
    }
}