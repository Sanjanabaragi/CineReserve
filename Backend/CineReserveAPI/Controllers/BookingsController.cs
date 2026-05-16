using CineReserveAPI.DTOs;
using CineReserveAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CineReserveAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookingsController : ControllerBase
    {
        private readonly BookingService _service;

        public BookingsController(BookingService service)
        {
            _service = service;
        }

        [Authorize]
        [HttpPost]
        public IActionResult BookSeats(
            BookingRequestDto dto)
        {
            int userId = int.Parse(
                User.FindFirstValue(
                    ClaimTypes.NameIdentifier));

            var result = _service.BookSeats(
                userId,
                dto);

            return Ok(result);
        }
    }
}