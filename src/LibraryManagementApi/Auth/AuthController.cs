using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using static LibraryManagementApi.Auth.RoleNames;

namespace LibraryManagementApi.Auth
{
    [ApiController]
    [Route(""api/[controller]"")]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userMgr;
        private readonly SignInManager<ApplicationUser> _signInMgr;
        private readonly JwtTokenService _jwt;

        public AuthController(UserManager<ApplicationUser> userMgr, SignInManager<ApplicationUser> signInMgr, JwtTokenService jwt)
        { _userMgr = userMgr; _signInMgr = signInMgr; _jwt = jwt; }

        public record LoginDto(string Email, string Password);
        public record RegisterDto(string Email, string Password, string Role);

        [HttpPost(""login"")]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            var user = await _userMgr.FindByEmailAsync(dto.Email);
            if (user == null) return Unauthorized();
            var ok = await _signInMgr.CheckPasswordSignInAsync(user, dto.Password, false);
            if (!ok.Succeeded) return Unauthorized();
            var roles = await _userMgr.GetRolesAsync(user);
            var (token, expiresIn) = _jwt.CreateToken(user.Id, user.Email!, roles);
            return Ok(new { token, expiresIn });
        }

        [HttpPost(""register"")]
        [Authorize(Roles = Librarian)]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            if (dto.Role != Librarian && dto.Role != Member) return BadRequest(""Invalid role"");
            var user = new ApplicationUser { UserName = dto.Email, Email = dto.Email, EmailConfirmed = true };
            var res = await _userMgr.CreateAsync(user, dto.Password);
            if (!res.Succeeded) return BadRequest(res.Errors);
            await _userMgr.AddToRoleAsync(user, dto.Role);
            return Created($""/api/auth/users/{user.Id}"", new { user.Id, user.Email, dto.Role });
        }
    }
}
