
using backendbiblioteca.DTO;
using backendbiblioteca.Services;
using Microsoft.AspNetCore.Mvc;

namespace backendbiblioteca.Controllers;

[ApiController]
[Route("api/livros")]
public class LivroController : ControllerBase
{
    private readonly LivroServices _service;

    public LivroController(LivroServices service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<List<LivroDto>>> Listar()
    {
        return Ok(await _service.ListarAtivosAsync());
    }
}
