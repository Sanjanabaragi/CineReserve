
using CineReserveAPI.DTOs;
using CineReserveAPI.Helpers;
using CineReserveAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace CineReserveAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AuthService _service;
        private readonly IConfiguration _config;

        public AuthController(
            AuthService service,
            IConfiguration config)
        {
            _service = service;
            _config = config;
        }

        [HttpPost("register")]
        public IActionResult Register(RegisterDto dto)
        {
            var user = _service.Register(dto);

            return Ok(user);
        }

        [HttpPost("login")]
        public IActionResult Login(LoginDto dto)
        {
            var user = _service.Login(dto);

            if (user == null)
                return Unauthorized("Invalid Credentials");

            var token = JwtHelper.GenerateToken(user, _config);

            return Ok(new
            {
                token
            });
        }
    }
}