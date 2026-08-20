using MyTask.Application.DTOs;

public interface IObterTarefasUseCase
{
    Task<IEnumerable<TarefaResponse>> ExecutarAsync();
}