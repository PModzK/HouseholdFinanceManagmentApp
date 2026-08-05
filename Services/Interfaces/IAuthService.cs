using HousholdFinanceManegementApp.DTOs.Auth;

namespace HousholdFinanceManegementApp.Services.Interfaces
{
    public interface IAuthService
    {
        Task RegisterAsync(RegisterDto dto);

        Task<AuthResponseDto> LoginAsync(LoginDto dto);
    }
}
