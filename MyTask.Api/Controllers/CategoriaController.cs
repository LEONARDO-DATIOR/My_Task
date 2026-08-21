using Microsoft.AspNetCore.Mvc;
using MyTask.Application.Services;

namespace MyTask.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class CategoriasController : ControllerBase
{
    private readonly ICategoriaService _categoriaService;

    public CategoriasController(ICategoriaService useCase)
    {
        _categoriaService = useCase;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var jsonResult = await _categoriaService.ObterTodasAsync();
        return Ok(jsonResult); 
    }
}