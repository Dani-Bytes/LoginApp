using Microsoft.AspNetCore.Mvc;

namespace SimpleApiExample.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SampleController : ControllerBase
    {
        // GET: api/sample
        [HttpGet]
        public IActionResult Get()
        {
            return Ok("Hello, World!");
        }

        // GET: api/sample/{id}
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            return Ok($"You requested data for ID: {id}");
        }
    }
}
