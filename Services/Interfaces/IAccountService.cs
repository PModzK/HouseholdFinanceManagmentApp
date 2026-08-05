using HousholdFinanceManegementApp.DTOs.FinancialAccount;

namespace HousholdFinanceManegementApp.Services.Interfaces
{
    public interface IAccountService
    {
        Task<AccountDto> CreateAsync(CreateAccountDto dto, int userId);

        Task<IEnumerable<AccountDto>> GetAllAsync(int userId);

        Task<AccountDto?> GetByIdAsync(int accountId, int userId);

        Task UpdateAsync(int accountId, UpdateAccountDto dto, int userId);

        Task DeleteAsync(int accountId, int userId);
    }
}
