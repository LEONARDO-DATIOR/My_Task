using Microsoft.AspNetCore.Mvc;

namespace MyTask.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class CategoriasController : ControllerBase
{
    private readonly IObterCategoriasUseCase _useCase;

    public CategoriasController(IObterCategoriasUseCase useCase)
    {
        _useCase = useCase;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var jsonResult = await _useCase.ExecutarAsync();
        return Ok(jsonResult); 
    }
}