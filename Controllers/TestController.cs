using Microsoft.AspNetCore.Mvc;

namespace MyFirstApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TestController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            return Ok("Hello Ali 🚀");
        }
    }
}