using Microsoft.AspNetCore.Mvc;
using ContactListBackend.Dtos;
using ContactListBackend.Services;

namespace ContactListBackend.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController(IAuthService authService) : ControllerBase
    {
        [HttpPost("login")]
        public async Task<ActionResult<LoginResponseDto>> Login(LoginRequestDto dto) =>
            Ok(await authService.LoginAsync(dto));
    }
}
