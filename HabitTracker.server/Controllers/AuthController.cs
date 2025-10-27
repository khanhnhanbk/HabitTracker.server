using HabitTracker.server.Dtos;
using HabitTracker.server.Services;
using Microsoft.AspNetCore.Mvc;

namespace HabitTracker.server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginDTO dto)
        {
            var result = _authService.Login(dto);
            if (result == null)
                return Unauthorized("Invalid credentials");

            return Ok(result);
        }

    }
}
