using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Demo1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TestController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetString()
        {
            return Ok("Hello, World!");
        }

        [HttpPost]
        public IActionResult Create([FromBody] string value)
        {
            return Ok("Added: " + value);
        }

        [HttpPut("{id:int}")]
        public IActionResult Update(int id, [FromBody] string value)
        {
            return Ok("Updated " + id + ": " + value);
        }

        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id)
        {
            return Ok("Deleted: " + id);
        }
    }
}
