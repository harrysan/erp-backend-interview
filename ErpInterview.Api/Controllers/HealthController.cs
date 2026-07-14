using Microsoft.AspNetCore.Mvc;

namespace ErpInterview.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HealthController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new
        {
            status = "OK",
            message = "ERP Interview API is running",
            timestamp = DateTime.UtcNow
        });
    }
}
