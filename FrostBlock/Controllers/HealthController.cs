using Microsoft.AspNetCore.Mvc;

namespace FrostBlock.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HealthController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new
        {
            status = "online",
            service = "FrostBlock API",
            timestamp = DateTime.UtcNow
        });
    }
}
