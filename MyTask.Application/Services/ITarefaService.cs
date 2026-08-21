using MyTask.Application.DTOs;

namespace MyTask.Application.Services;

public interface ITarefaService
{
    Task<IEnumerable<TarefaResponse>> ObterTodasAsync();
    // Adicione os outros contratos aqui (Criar, Atualizar, Deletar...)
}