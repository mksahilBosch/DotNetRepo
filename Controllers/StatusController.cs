using Microsoft.AspNetCore.Mvc;

namespace DotNetRepo.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StatusController : ControllerBase
    {
        [HttpGet("GetStatus")]
        public IActionResult GetStatus()
        {
            return Ok("Hello World");
        }
    }
}