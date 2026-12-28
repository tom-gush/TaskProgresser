using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TaskProgresser.Api.Data;

namespace TaskProgresser.Api.Controllers
{
    [ApiController]
    [Route("api")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public class HealthController : ControllerBase
    {
        [HttpGet("health")]
        [HttpHead("health")]
        public IActionResult Health() => Ok();

        [HttpGet("health/db")]
        [HttpHead("health/db")]
        public async Task<IActionResult> healthDb(AppDbContext appDbContext)
        {
            try
            {
                await appDbContext.Database.ExecuteSqlRawAsync("SELECT 1");
                return Ok();
            }
            catch { return StatusCode(503); }
        }
    }
}
