using Application.Services.AuthService;
using Application.Services.AuthService.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController (IAuthService authService)
        {
            _authService = authService;
        }
        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto input)
        {
            var result = await _authService.Login(input);

            return Ok(result);
        }
        
        [HttpPatch]
        public async Task<IActionResult> ChangeUserPassword([FromBody] ChangeUserPasswordDto input)
        {
            await _authService.ChangeUserPasword(input);

            return Ok();
        }
        [AllowAnonymous]
        [HttpPost("RefreshToken")]
        public async Task<IActionResult> RefreshToken ([FromBody] RefreshAccessTokenDto input)
        {
            var result = await _authService.RefreshToken(input);

            if (result == null)
            {
                return Unauthorized();
            }

            return Ok (result);
        }

        [HttpDelete]
        public async Task<IActionResult> LogOut ([FromBody] RefreshTokenDto input)
        {
            await _authService.LogOut(input);

            return Ok();
        }
    }
}
