using MediCareCMSWebApi.Models;
using MediCareCMSWebApi.Service;
using MediCareCMSWebApi.ViewModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace MediCareCMSWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginsController : ControllerBase
    {
        private readonly ILoginService _loginService;
        private readonly IConfiguration _configuration;
        private readonly MediCareDbContext _context;

        public LoginsController(ILoginService loginService, IConfiguration configuration, MediCareDbContext context)
        {
            _loginService = loginService;
            _configuration = configuration;
            _context = context;
        }

        // POST api/Logins  { "username": "...", "password": "..." }
        // (was GET api/Logins/{username}/{password}: that put the password in the URL and in server logs)
        [AllowAnonymous]
        [HttpPost]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            var dbUser = _loginService.AuthenticateUser(request.Username, request.Password);
            if (dbUser == null)
                return Unauthorized(new { message = "Invalid username or password" });

            int? doctorId = null;
            int? pharmacistId = null;

            if (string.Equals(dbUser.RoleName, "Doctor", StringComparison.OrdinalIgnoreCase))
            {
                doctorId = _context.Doctors
                    .Where(d => d.Username == dbUser.Username)
                    .Select(d => (int?)d.DoctorId)
                    .FirstOrDefault();
            }
            else if (string.Equals(dbUser.RoleName, "Pharmacist", StringComparison.OrdinalIgnoreCase))
            {
                pharmacistId = _context.Pharmacists
                    .Where(p => p.Username == dbUser.Username)
                    .Select(p => (int?)p.PharmacistId)
                    .FirstOrDefault();
            }

            return Ok(new
            {
                uName = dbUser.Username,
                roleId = dbUser.RoleId,
                doctorId,
                pharmacistId,
                token = GenerateJWTToken(dbUser, doctorId)
            });
        }

        private string GenerateJWTToken(User dbUser, int? doctorId)
        {
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, dbUser.Username),
                new Claim(ClaimTypes.Role, dbUser.RoleId.ToString()),
                new Claim(ClaimTypes.Role, dbUser.RoleName ?? "Unknown")
            };
            if (doctorId.HasValue)
                claims.Add(new Claim("doctorId", doctorId.Value.ToString()));

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Issuer"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(30),
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
