using Medical.Application.DTO;
using Medical.Application.Service.Interface;
using Microsoft.AspNetCore.Mvc;

namespace Medical.PL.API.Controllers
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
        [HttpPost("register")]
        public async Task<IActionResult> Register(UserRegisterRequest userDto)
        {
            var user = await _authService.RegisterAsync(userDto);
            return Ok(user);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(UserLoginRequest userDto)
        {
            var user = await _authService.LoginAsync(userDto);
            return Ok(user);
        }

        [HttpPost("refresh/token")]
        public async Task<IActionResult> RefreshToken([FromBody] string token)
        {
            return Ok(await _authService.RefreshTokenAsync(token));
        }

        [HttpPost("logout")]
        public async Task<IActionResult> Logout([FromBody] string token)
        {
            var isLogout = await _authService.Logout(token);
            if (isLogout)
                return Ok("You logout successfuly");
            else
                return BadRequest("error in logout");
        }
    }
}





