using MyTask.Application.DTOs;

namespace MyTask.Application.Services;

public interface ICategoriaService
{
    Task<IEnumerable<CategoriaResponse>> ObterTodasAsync();
    // Adicione os outros contratos aqui (Criar, Atualizar, Deletar...)
}