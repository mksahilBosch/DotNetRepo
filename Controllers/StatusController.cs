using Microsoft.AspNetCore.Mvc;

namespace DotNetRepo.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class StatusController : ControllerBase
    {
        [HttpGet]
        [Route("status")]
        public IActionResult GetStatus()
        {
            return Ok(new { service = "up" });
        }
    }
}