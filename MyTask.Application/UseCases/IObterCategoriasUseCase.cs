using MyTask.Application.DTOs;

public interface IObterCategoriasUseCase
{
    Task<IEnumerable<CategoriaResponse>> ExecutarAsync();
}