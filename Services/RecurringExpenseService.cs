using HouseholdFinanceManagementApp.Data;
using HousholdFinanceManegementApp.DTOs.RecurringExpense;
using HousholdFinanceManegementApp.Models;
using HousholdFinanceManegementApp.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;


namespace HousholdFinanceManegementApp.Services
{
    public class RecurringExpenseService : IRecurringExpenseService
    {
        private readonly ApplicationDbContext _context;
        private readonly IAccountAuthorizationService _authorizationService;

        public RecurringExpenseService(ApplicationDbContext context, IAccountAuthorizationService authorizationService)
        {
            _context = context;
            _authorizationService = authorizationService;
        }

        public async Task<RecurringExpenseDto> CreateAsync(int accountId, int userId, CreateRecurringExpenseDto dto)
        {
            await _authorizationService.GetAuthorizedMemberAsync(accountId, userId,
                role => role != AccountRole.ReadOnly);

            if (dto.CategoryId is not null)
            {
                var categoryExists = await _context.Categories
                    .AnyAsync(c => c.Id == dto.CategoryId && c.FinancialAccountId == accountId);

                if (!categoryExists)
                    throw new Exception("Selected category does not exist");
            }

            var recurringExpense = new RecurringExpense
            {
                Amount = dto.Amount,
                Description = dto.Description,
                FinancialAccountId = accountId,
                CreatedByUserId = userId,
                CategoryId = dto.CategoryId,
                Frequency = dto.Frequency,
                Interval = dto.Interval,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                NextRunDate = dto.StartDate,
                IsActive = true
            };

            _context.RecurringExpenses.Add(recurringExpense);
            await _context.SaveChangesAsync();

            return await MapToDtoAsync(recurringExpense);
        }

        public async Task<IEnumerable<RecurringExpenseDto>> GetAllAsync(int accountId)
        {
            return await _context.RecurringExpenses
                .Where(r => r.FinancialAccountId == accountId)
                .OrderBy(r => r.NextRunDate)
                .Select(r => new RecurringExpenseDto
                {
                    Id = r.Id,
                    Amount = r.Amount,
                    Description = r.Description,
                    CategoryId = r.CategoryId,
                    CategoryName = r.Category != null ? r.Category.Name : null,
                    Frequency = r.Frequency,
                    Interval = r.Interval,
                    StartDate = r.StartDate,
                    EndDate = r.EndDate,
                    NextRunDate = r.NextRunDate,
                    IsActive = r.IsActive
                })
                .ToListAsync();
        }

        public async Task<RecurringExpenseDto?> GetByIdAsync(int accountId, int recurringExpenseId)
        {
            var recurringExpense = await _context.RecurringExpenses
                .SingleOrDefaultAsync(r =>
                    r.Id == recurringExpenseId &&
                    r.FinancialAccountId == accountId);

            if (recurringExpense is null)
                return null;

            return await MapToDtoAsync(recurringExpense);
        }

        public async Task UpdateAsync(int accountId, int recurringExpenseId, int userId, UpdateRecurringExpenseDto dto)
        {
            await _authorizationService.GetAuthorizedMemberAsync(accountId, userId,
                role => role != AccountRole.ReadOnly);

            var recurringExpense = await _context.RecurringExpenses
                .SingleOrDefaultAsync(r => r.Id == recurringExpenseId && r.FinancialAccountId == accountId);

            if (recurringExpense is null)
                throw new Exception("The recurring expense does not exist");

            if (dto.CategoryId is not null)
            {
                var categoryExists = await _context.Categories
                    .AnyAsync(c => c.Id == dto.CategoryId && c.FinancialAccountId == accountId);

                if (!categoryExists)
                    throw new Exception("Selected category does not exist");
            }

            recurringExpense.Amount = dto.Amount;
            recurringExpense.Description = dto.Description;
            recurringExpense.CategoryId = dto.CategoryId;
            recurringExpense.Frequency = dto.Frequency;
            recurringExpense.Interval = dto.Interval;
            recurringExpense.EndDate = dto.EndDate;
            recurringExpense.IsActive = dto.IsActive;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int accountId, int recurringExpenseId, int userId)
        {
            await _authorizationService.GetAuthorizedMemberAsync(accountId, userId,
                role => role != AccountRole.ReadOnly);

            var recurringExpense = await _context.RecurringExpenses
                .SingleOrDefaultAsync(r => r.Id == recurringExpenseId && r.FinancialAccountId == accountId);

            if (recurringExpense is null)
                throw new Exception("The recurring expense does not exist");

            _context.RecurringExpenses.Remove(recurringExpense);
            await _context.SaveChangesAsync();
        }

        private async Task<RecurringExpenseDto> MapToDtoAsync(RecurringExpense recurringExpense)
        {
            var categoryName = recurringExpense.CategoryId.HasValue
                ? await _context.Categories
                    .Where(c => c.Id == recurringExpense.CategoryId)
                    .Select(c => c.Name)
                    .FirstOrDefaultAsync()
                : null;

            return new RecurringExpenseDto
            {
                Id = recurringExpense.Id,
                Amount = recurringExpense.Amount,
                Description = recurringExpense.Description,
                CategoryId = recurringExpense.CategoryId,
                CategoryName = categoryName,
                Frequency = recurringExpense.Frequency,
                Interval = recurringExpense.Interval,
                StartDate = recurringExpense.StartDate,
                EndDate = recurringExpense.EndDate,
                NextRunDate = recurringExpense.NextRunDate,
                IsActive = recurringExpense.IsActive
            };
        }
    }
}
