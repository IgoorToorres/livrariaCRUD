
using Microsoft.AspNetCore.Mvc;

namespace livrariaCRUD.Controllers;

[Route("api/[controller]")]
[ApiController]
public abstract class BaseController : ControllerBase
{
    [HttpGet("heatlthy")]
    public IActionResult Healthy()
    {
        return Ok("api rodando!");
    }
}