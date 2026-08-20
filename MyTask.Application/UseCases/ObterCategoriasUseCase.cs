using MyTask.Application.DTOs;
using MyTask.Domain.Interfaces;

namespace MyTask.Application.UseCases;

public class ObterCategoriasUseCase : IObterCategoriasUseCase
{
    private readonly ICategoriaRepository _repository;

    public ObterCategoriasUseCase(ICategoriaRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<CategoriaResponse>> ExecutarAsync()
    {
        var categorias = await _repository.ObterTodosAsync();
        return categorias.Select(c => new CategoriaResponse(c.Id, c.Nome, c.Nivel));
    }
}