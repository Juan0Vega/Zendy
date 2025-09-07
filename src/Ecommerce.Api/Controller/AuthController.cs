using Ecommerce.Application.Interfaces;
using Ecommerce.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.Api.Controller
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthRepository _authService;

        public AuthController(IAuthRepository authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto model)
        {
            var register = new AuthDto.RegisterDto{ 
                
                Email = model.Email,
                Password = model.Password
            };
            var userId = await _authService.Register(register);
            return Ok(new { UserId = userId, Message = "Usuario registrado correctamente" });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto model)
        {
            var login = new AuthDto.LoginDto
            {
                Email = model.Email,
                Password = model.Password
            };
            var token = await _authService.Login(login);
            return Ok(new { Token = token });
        }
    }

    public record RegisterDto(string Email, string Password);
    public record LoginDto(string Email, string Password);
}
