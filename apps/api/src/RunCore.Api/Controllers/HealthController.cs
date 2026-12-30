using Microsoft.AspNetCore.Mvc;

namespace RunCore.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HealthController : ControllerBase
{
    [HttpGet]
    public IActionResult GetHealth()
    {
        return Ok(new
        {
            status = "healthy",
            service = "RunCore.Api"
        });
    }

}
