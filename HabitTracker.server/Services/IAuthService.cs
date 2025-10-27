using HabitTracker.server.Dtos;

namespace HabitTracker.server.Services
{
    public interface IAuthService
    {
        AuthResponseDTO Login(LoginDTO loginDto);
    }
}
