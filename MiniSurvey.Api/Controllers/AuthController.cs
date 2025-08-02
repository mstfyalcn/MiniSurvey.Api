using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniSurvey.Data.Models;
using MiniSurvey.Data.Models.Entities;
using MiniSurvey.Service.Interfaces;
using System.Linq;

namespace MiniSurvey.Api.Controllers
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
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] LoginDto loginData)
        {
            var result = await _authService.LoginAsync(loginData.Username, loginData.Password);
            if (result.Success)
                return Ok(new { Token = result.Token });
            else
                return Unauthorized(new { message = result.ErrorMessage ?? "Login failed." });
        }

        [HttpPost("register")]
        [AllowAnonymous]
        public async Task<IActionResult> Register([FromBody] User newUser)
        {
            var result = await _authService.RegisterAsync(newUser);
            if (result.Success)
                return Ok(new { message = "User registered successfully" });
            else
                return BadRequest(new { error = result.ErrorMessage });
        }
    }
}
