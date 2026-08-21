using Xunit;
using MyTask.Domain.Interfaces;
using MyTask.Application.Services;

namespace MyTask.Tests.Application.Services;

// =================================================================
// 1. VOCÊ CRIA A CLASSE FAKE AQUI (Pode ser no mesmo arquivo por enquanto)
// =================================================================
public class CategoriaRepositoryFake : ICategoriaRepository
{
    public Task<IEnumerable<Categoria>> ObterTodasAsync()
    {
        var lista = new List<Categoria> { new Categoria { Id = 1, Nome = "Teste Fake" } };
        return Task.FromResult((IEnumerable<Categoria>)lista);
    }
}

// =================================================================
// 2. A SUA CLASSE DE TESTES
// =================================================================
public class CategoriaServiceTests
{
    [Fact] 
    public async Task ObterTodasAsync_DeveRetornarListaConvertidaParaDTO()
    {
        var repositoryFake = new CategoriaRepositoryFake();
        var service = new CategoriaService(repositoryFake);

        var resultado = await service.ObterTodasAsync();

        // ------------------------------------------
        // ASSERT (Verificação)
        // ------------------------------------------
        Assert.NotNull(resultado); 
        Assert.Single(resultado);
        Assert.Equal("Teste Fake", resultado.First().Nome);
    }
}