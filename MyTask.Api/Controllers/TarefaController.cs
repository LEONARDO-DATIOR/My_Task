using Microsoft.AspNetCore.Mvc;

namespace MyTask.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class TarefasController : ControllerBase
{
    private readonly IObterTarefasUseCase _useCase;

    public TarefasController(IObterTarefasUseCase useCase)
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