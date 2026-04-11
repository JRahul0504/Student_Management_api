using API_Student_Management.DTOs;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace API_Student_Management.Services
{
    public class AuthService : IAuthService
    {
        private readonly IConfiguration _config;

        public AuthService(IConfiguration config)
        {
            _config = config;
        }

        public string GenerateToken(LoginDto dto)
        {
            if (dto.Username != "admin" || dto.Password != "admin123")
                throw new Exception("Invalid credentials");

            var jwtKey = _config["Jwt:Key"]
                         ?? throw new Exception("JWT Key missing");

            var key = Encoding.UTF8.GetBytes(jwtKey);

            var token = new JwtSecurityToken(
                expires: DateTime.UtcNow.AddHours(1),
                signingCredentials: new SigningCredentials(
                    new SymmetricSecurityKey(key),
                    SecurityAlgorithms.HmacSha256)
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}