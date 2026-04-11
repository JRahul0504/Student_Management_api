using API_Student_Management.DTOs;

namespace API_Student_Management.Services
{
    public interface IAuthService
    {
        string GenerateToken(LoginDto dto);
    }
}