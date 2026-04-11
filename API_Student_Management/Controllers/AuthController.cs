using API_Student_Management.DTOs;
using API_Student_Management.Services;
using Microsoft.AspNetCore.Mvc;

namespace API_Student_Management.Controllers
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
        public IActionResult Login(LoginDto dto)
        {
            var token = _authService.GenerateToken(dto);

            if (token == null)
                return Unauthorized();

            return Ok(new { token });
        }
    }
}