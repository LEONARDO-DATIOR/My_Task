using MyTask.Application.DTOs;
using MyTask.Application.Services;
using MyTask.Domain.Interfaces;

namespace MyTask.Application.Services;

public class CategoriaService : ICategoriaService
{
    private readonly ICategoriaRepository _repository;

    public CategoriaService(ICategoriaRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<CategoriaResponse>> ObterTodasAsync()
    {
        var categorias = await _repository.ObterTodasAsync();
        
        // Converte a entidade do domínio para o DTO de saída
        return categorias.Select(categoria => new CategoriaResponse(categoria.Id, categoria.Nome, categoria.Nivel));
    }
}