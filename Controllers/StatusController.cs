using Microsoft.AspNetCore.Mvc;

namespace MyProject.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StatusController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetResult()
        {
            return Ok(new { message = "API is running", time = DateTime.UtcNow });
        }
    }
}