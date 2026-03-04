
using ChatApp.Dtos;
using ChatApp.Models;
using ChatApp.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ChatApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {

        private readonly UserManager<ApplicationUser> _userManager;
        private readonly JwtTokenService _tokenService;

        public AuthController(
            UserManager<ApplicationUser> userManager,
            JwtTokenService tokenService)
        {
            _userManager = userManager;
            _tokenService = tokenService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            var existingUser = await _userManager
            .Users
            .FirstOrDefaultAsync(x => x.PhoneNumber == dto.PhoneNumber);

            if (existingUser != null)
                return BadRequest("Phone number already registered");

            var user = new ApplicationUser
            {
                Id = Guid.NewGuid(),
                FullName = dto.FullName,
                PhoneNumber = dto.PhoneNumber,
                UserName = dto.PhoneNumber
            };

            var result = await _userManager.CreateAsync(user, dto.Password);

            if (!result.Succeeded)
                return BadRequest(result.Errors);

            await _userManager.AddToRoleAsync(user, "User");

            return Ok("User created successfully");
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var user = await _userManager
        .Users
        .FirstOrDefaultAsync(x => x.PhoneNumber == dto.PhoneNumber);

            if (user == null)
                return Unauthorized("Invalid phone or password");

            var valid = await _userManager.CheckPasswordAsync(user, dto.Password);

            if (!valid)
                return Unauthorized("Invalid phone or password");

            var roles = await _userManager.GetRolesAsync(user);

            var token = _tokenService.GenerateToken(user, roles);

            return Ok(new { token });
        }
    }
}