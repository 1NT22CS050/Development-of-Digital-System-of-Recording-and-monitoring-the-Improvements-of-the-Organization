//AuthController.cs
using Microsoft.AspNetCore.Mvc;
using AQIP_WebAPI.Models;
using System.Linq;

namespace AQIP_WebAPI.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AuthController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest login)
        {
            if (login == null ||
                string.IsNullOrWhiteSpace(login.username) ||
                string.IsNullOrWhiteSpace(login.password) ||
                string.IsNullOrWhiteSpace(login.department))
            {
                return BadRequest("All fields are required");
            }

            var user = _context.Users
                .FirstOrDefault(u =>
                    u.Username.ToLower() == login.username.Trim().ToLower() &&
                    u.Password == login.password.Trim() &&
                    (u.Department.ToLower() == login.department.Trim().ToLower()
                     || u.Department == "ALL")
                );

            if (user == null)
                return Unauthorized("Invalid credentials");

            return Ok(new
            {
                username = user.Username,
                department = user.Department,
                role = user.Role
            });
        }
    }
}
