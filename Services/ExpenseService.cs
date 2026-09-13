using HouseholdFinanceManagementApp.Data;
using HousholdFinanceManegementApp.DTOs.Category;
using HousholdFinanceManegementApp.DTOs.Expense;
using HousholdFinanceManegementApp.DTOs.FinancialAccount;
using HousholdFinanceManegementApp.Models;
using HousholdFinanceManegementApp.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;

namespace HousholdFinanceManegementApp.Services
{
    public class ExpenseService : IExpenseService
    {
        private readonly ApplicationDbContext _context;
        private readonly IAccountAuthorizationService _authorizationService;
        public ExpenseService(ApplicationDbContext context, IAccountAuthorizationService authorizationService)
        {
            _context = context;
            _authorizationService = authorizationService;
        }

        public async Task<ExpenseDto> CreateAsync(int accountId, int userId, CreateExpenseDto dto)
        {
            await _authorizationService.GetAuthorizedMemberAsync(accountId, userId,
                role => role != AccountRole.ReadOnly);

            var expense = new Expense
            {
                Amount = dto.Amount,
                Description = dto.Description,
                TransactionDate = dto.TransactionDate,
                CategoryId = dto.CategoryId,
                FinancialAccountId = accountId,
                CreatedByUserId = userId
            };

            _context.Expenses.Add(expense);
            await _context.SaveChangesAsync();

            return new ExpenseDto
            {
                Id = expense.Id,
                Amount = expense.Amount,
                Description = expense.Description,
                TransactionDate = expense.TransactionDate,
                CategoryId = expense.CategoryId
            };
        }

        public async Task<IEnumerable<ExpenseDto>> GetAllAsync(int accountId)
        {
            return await _context.Expenses
                .Where(e => e.FinancialAccountId == accountId)
                .OrderByDescending(e => e.TransactionDate)
                .Select(e => new ExpenseDto
                {
                    Id = e.Id,
                    Amount = e.Amount,
                    Description = e.Description,
                    TransactionDate = e.TransactionDate,
                    CategoryId = e.CategoryId
                })
                .ToListAsync();
        }

        public async Task<ExpenseDto?> GetByIdAsync(int accountId, int expenseId)
        {
            var expense = await _context.Expenses
                .SingleOrDefaultAsync(e =>
                    e.Id == expenseId &&
                    e.FinancialAccountId == accountId);

            if (expense is null)
                return null;

            return new ExpenseDto
            {
                Id = expense.Id,
                Amount = expense.Amount,
                Description = expense.Description,
                TransactionDate = expense.TransactionDate,
                CategoryId = expense.CategoryId
            };
        }

        public async Task UpdateAsync(int accountId, int expenseId, int userId, UpdateExpenseDto dto)
        {
            await _authorizationService.GetAuthorizedMemberAsync(accountId, userId,
                role => role != AccountRole.ReadOnly);

            var expense = await _context.Expenses
                .SingleOrDefaultAsync(e => e.Id == expenseId && e.FinancialAccountId == accountId);

            if (expense is null)
                throw new Exception("The expense does not exist");

            expense.Amount = dto.Amount;
            expense.Description = dto.Description;
            expense.TransactionDate = dto.TransactionDate;
            expense.CategoryId = dto.CategoryId;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int accountId, int expenseId, int userId)
        {
            await _authorizationService.GetAuthorizedMemberAsync(accountId, userId,
                role => role != AccountRole.ReadOnly);

            var expense = await _context.Expenses
                .SingleOrDefaultAsync(e => e.Id == expenseId && e.FinancialAccountId == accountId);

            if (expense is null)
                throw new Exception("The expense does not exist");

            _context.Expenses.Remove(expense);
            await _context.SaveChangesAsync();
        }

    }
}
