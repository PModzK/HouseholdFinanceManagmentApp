using HousholdFinanceManegementApp.DTOs.FinancialAccount;
using HousholdFinanceManegementApp.DTOs.Income;

namespace HousholdFinanceManegementApp.Services.Interfaces
{
    public interface IIncomeService
    {
        Task<IncomeDto> CreateAsync(int accountId, int userId, CreateIncomeDto dto);

        Task<IEnumerable<IncomeDto>> GetAllAsync(int accountId);

        Task<IncomeDto?> GetByIdAsync(int accountId, int incomeId);

        Task UpdateAsync(int accountId, int incomeId, int userId, UpdateIncomeDto dto);

        Task DeleteAsync(int accountId, int incomeId, int userId);
    }
}

