using Microsoft.AspNetCore.Mvc;
using Core.Domain.Interfaces;

namespace Presentation.Controllers;

[ApiController]
[Route("api/cats")]
public class CatsController : ControllerBase
{
    private readonly ICatRepository _repository;

    public CatsController(ICatRepository repository)
    {
        _repository = repository;
    }

    // Endpoint: api/cats/fact (Requisito 2.a)
    [HttpGet("fact")]
    public async Task<IActionResult> GetFact()
    {
        var cat = await _repository.GetRandomCatAsync();
        return Ok(new { fact = cat.Fact });
    }

    // Endpoint: api/cats/gif (Requisito 2.b)
    [HttpGet("gif")]
    public async Task<IActionResult> GetGif()
    {
        var cat = await _repository.GetRandomCatAsync();
        return Ok(new { url = cat.Url });
    }
}