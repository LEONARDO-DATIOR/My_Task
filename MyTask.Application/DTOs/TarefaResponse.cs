namespace MyTask.Application.DTOs;

// O DTO define exatamente como o JSON final vai ficar
public record TarefaResponse(int Id, string Nome, string Descricao);