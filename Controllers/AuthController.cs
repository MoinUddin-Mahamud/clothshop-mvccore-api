using ClothShopManagement_API.Data;
using ClothShopManagement_API.Helpers;
using ClothShopManagement_API.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ClothShopManagement_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;

        public AuthController(ApplicationDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        // POST: api/auth/login
        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<ActionResult<LoginResponseModel>> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.UserName == model.UserName && u.IsActive);

            if (user == null || !BCrypt.Net.BCrypt.Verify(model.Password, user.Password))
                return Unauthorized(new { message = "Invalid username or password" });

            var token = JwtHelper.GenerateToken(
                user.UserId, user.UserName, user.UserRole, _configuration);

            return Ok(new LoginResponseModel
            {
                Token    = token,
                UserId   = user.UserId,
                UserName = user.UserName,
                UserRole = user.UserRole
            });
        }
    }
}
