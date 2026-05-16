using CineReserveAPI.Models;
using CineReserveAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CineReserveAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MoviesController : ControllerBase
    {
        private readonly MovieService _service;

        public MoviesController(MovieService service)
        {
            _service = service;
        }

        [HttpGet]
        public IActionResult GetMovies()
        {
            return Ok(_service.GetMovies());
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public IActionResult AddMovie(Movie movie)
        {
            var result = _service.AddMovie(movie);

            return Ok(result);
        }
    }
}