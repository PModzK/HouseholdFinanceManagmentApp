using HousholdFinanceManegementApp.DTOs.Expense;
using HousholdFinanceManegementApp.DTOs.FinancialAccount;
using HousholdFinanceManegementApp.Models;

namespace HousholdFinanceManegementApp.Services.Interfaces
{
    public interface IExpenseService
    {
        Task<ExpenseDto> CreateAsync(int accountId, int userId, CreateExpenseDto dto);

        Task<IEnumerable<ExpenseDto>> GetAllAsync(int accountId);

        Task<ExpenseDto?> GetByIdAsync(int accountId, int expenseId);

        Task UpdateAsync(int accountId, int expenseId, int userId, UpdateExpenseDto dto);

        Task DeleteAsync(int accountId, int expenseId, int userId);
    }
}

