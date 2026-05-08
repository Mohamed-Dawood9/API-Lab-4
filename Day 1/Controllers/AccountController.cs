using Day_1.DTOs;
using Day_1.Interfaces;
using Day_1.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Day_1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly IAuthService _AuthService;

        public AccountController(UserManager<AppUser> userManager, IAuthService authService)
        {
            _userManager = userManager;
            _AuthService = authService;
        }


        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            var user = new AppUser
            {
                UserName = dto.UserName,
                Email = dto.Email,
                FullName = dto.FirstName + " " + dto.LastName


            };

            var result = await _userManager.CreateAsync(user, dto.Password);

            if (!result.Succeeded)
                return BadRequest(result.Errors);

            await _userManager.AddToRoleAsync(user, "User");

            var authResponse = await _AuthService.CreateAccessTokenAsync(user);

            return Ok(authResponse);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);

            if (user == null || !await _userManager.CheckPasswordAsync(user, dto.Password))
                return Unauthorized("Invalid email or password");

            var authResponse = await _AuthService.CreateAccessTokenAsync(user);

            return Ok(authResponse);
        }


        [HttpPost("refresh")]
        public async Task<IActionResult> RefreshToken(string refreshToken)
        {
            var result = await _AuthService.RefreshTokenAsync(refreshToken);

            if (result == null)
                return Unauthorized("Invalid or expired refresh token");

            return Ok(result);
        }

        [HttpPost("logout")]
        public async Task<IActionResult> Logout(string refreshToken)
        {
            var success = await _AuthService.RevokeRefreshTokenAsync(refreshToken);

            if (!success)
                return NotFound("Token not found");

            return Ok("Logged out successfully");
        }


        [HttpGet("me")]
        public IActionResult Me()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            return Ok(new
            {
                Id = userId,
                Email = User.FindFirstValue(ClaimTypes.Email),
                Roles = User.FindAll(ClaimTypes.Role).Select(r => r.Value)
            });
        }
    }
}
