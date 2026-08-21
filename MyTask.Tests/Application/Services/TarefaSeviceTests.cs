using Xunit;

using MyTask.Domain.Interfaces;
using MyTask.Domain.Entitys;

namespace MyTask.Tests.Application.Services;
public class TarefaRepositoryFake : ITarefaRepository
{
    public Task<IEnumerable<Tarefa>> ObterTodasAsync()
    {
        var lista = new List<Tarefa> { new Tarefa { Id = 1, Nome = "Teste Fake" } };
        return Task.FromResult((IEnumerable<Tarefa>)lista);
    }
}

public class TarefaServiceTests
{
    [Fact]
    public async Task ObterTodasAsync_DeveRetornarListaConvertidaParaDTO()
    {
        var repositoryFake = new TarefaRepositoryFake();
        var service = new TarefaService(repositoryFake);

        var resultado = await service.ObterTodasAsync();

        Assert.NotNull(resultado);
        Assert.Single(resultado);
        Assert.Equal("Teste Fake", resultado.First().Nome);
    }
}