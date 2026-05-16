using CineReserveAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CineReserveAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AnalyticsController : ControllerBase
    {
        private readonly AnalyticsService _service;

        public AnalyticsController(
            AnalyticsService service)
        {
            _service = service;
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("{movieId}")]
        public IActionResult GetAnalytics(
            int movieId)
        {
            return Ok(
                _service.GetAnalytics(movieId));
        }
    }
}