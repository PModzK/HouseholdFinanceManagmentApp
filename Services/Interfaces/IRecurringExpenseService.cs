using HousholdFinanceManegementApp.DTOs.RecurringExpense;

namespace HousholdFinanceManegementApp.Services.Interfaces
{
    public interface IRecurringExpenseService
    {
        Task<RecurringExpenseDto> CreateAsync(int accountId, int userId, CreateRecurringExpenseDto dto);

        Task<IEnumerable<RecurringExpenseDto>> GetAllAsync(int accountId);

        Task<RecurringExpenseDto?> GetByIdAsync(int accountId, int recurringExpenseId);

        Task UpdateAsync(int accountId, int recurringExpenseId, int userId, UpdateRecurringExpenseDto dto);

        Task DeleteAsync(int accountId, int recurringExpenseId, int userId);
    }
}
