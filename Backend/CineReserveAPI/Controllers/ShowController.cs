using CineReserveAPI.DTOs;
using CineReserveAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CineReserveAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ShowsController : ControllerBase
    {
        private readonly ShowtimeService _service;

        public ShowsController(ShowtimeService service)
        {
            _service = service;
        }

        [HttpGet]
        public IActionResult GetShows()
        {
            return Ok(_service.GetShows());
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public IActionResult AddShow(CreateShowDto dto)
        {
            var result = _service.AddShow(dto);

            return Ok(result);
        }
    }
}