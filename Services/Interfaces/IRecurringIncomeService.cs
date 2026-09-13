using HousholdFinanceManegementApp.DTOs.RecurringIncome;

namespace HousholdFinanceManegementApp.Services.Interfaces
{
    public interface IRecurringIncomeService
    {
        Task<RecurringIncomeDto> CreateAsync(int accountId, int userId, CreateRecurringIncomeDto dto);

        Task<IEnumerable<RecurringIncomeDto>> GetAllAsync(int accountId);

        Task<RecurringIncomeDto?> GetByIdAsync(int accountId, int recurringIncomeId);

        Task UpdateAsync(int accountId, int recurringIncomeId, int userId, UpdateRecurringIncomeDto dto);

        Task DeleteAsync(int accountId, int recurringIncomeId, int userId);
    }
}
