using LoginApi.Models;
using LoginApi.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LoginApi.Services; // For TokenService

namespace LoginApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LoginController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly TokenService _tokenService;

        public LoginController(AppDbContext context, TokenService tokenService)
        {
            _context = context;
            _tokenService = tokenService;
        }


        // public LoginController(AppDbContext context)
        // {
        //     _context = context;
        // }

        [HttpPost]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
         
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Username == request.Username);

            if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            {
                return Unauthorized(new { message = "Invalid username or password" });
            }
            var token = _tokenService.GenerateJwtToken(user);
            // return Ok(new { message = "Login successful" });
            return Ok(new
    {
        token,
        username = user.Username
    });
        }
    }
}
