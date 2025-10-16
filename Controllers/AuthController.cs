using Microsoft.AspNetCore.Mvc;
using LAB06_juanchoque.Models; 
using LAB06_juanchoque.Data;
using LAB06_juanchoque.Helpers;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.AspNetCore.Authorization; 

namespace LAB06_juanchoque.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly AppDbContext _context;
        
        public AuthController(IConfiguration configuration, AppDbContext context)
        {
            _configuration = configuration;
            _context = context;
        }
        
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginModel login)
        {
            var user = await _context.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Username == login.Username);

            if (user == null)
            {
                return Unauthorized(); 
            }

            if (!PasswordHelper.VerifyPassword(login.Password!, user.HashedPassword))
            {
                return Unauthorized();
            }

            var claims = new[]
            {
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Role, user.Role) // Rol obtenido de la BD
            };
            
            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_configuration["Jwt:SecretKey"]!));
            
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddMinutes(30),
                signingCredentials: creds
            );
            
            return Ok(new 
            { 
                token = new JwtSecurityTokenHandler().WriteToken(token) 
            });
        }

        [Authorize(Roles = "Admin")] 
        [HttpGet("admin-data")]
        public IActionResult GetAdminData()
        {
            return Ok(new { Message = "Datos confidenciales solo para el rol Administrador" });
        }
        
        [Authorize(Policy = "SoloLectura")]
        [HttpGet("public-reports")]
        public IActionResult GetReaderData()
        {
            return Ok(new { Reporte = "Informe público accesible para el rol Lector" });
        }
        
        [Authorize(Roles = "Warehouse")] 
        [HttpPost("inventory-update")]
        public IActionResult UpdateInventory()
        {
            return Ok(new { Status = "Success", Message = "El inventario ha sido actualizado por un usuario de Almacén." });
        }
    }
}
