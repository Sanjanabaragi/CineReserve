using CineReserveAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace CineReserveAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SeatsController : ControllerBase
    {
        private readonly SeatService _service;

        public SeatsController(SeatService service)
        {
            _service = service;
        }

        [HttpPost("generate")]
        public IActionResult GenerateSeats()
        {
            _service.GenerateSeats();

            return Ok("Seats Generated");
        }

        [HttpGet("{showtimeId}")]
        public IActionResult GetSeats(int showtimeId)
        {
            return Ok(_service.GetSeatsByShow(showtimeId));
        }
    }
}