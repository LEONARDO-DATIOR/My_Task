using Microsoft.AspNetCore.Mvc;
using MyTask.Application.Services;

namespace MyTask.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class TarefasController : ControllerBase
{
    private readonly ITarefaService _TarefaService;

    public TarefasController(ITarefaService useCase)
    {
        _TarefaService = useCase;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var jsonResult = await _TarefaService.ObterTodasAsync();
        return Ok(jsonResult); 
    }
}