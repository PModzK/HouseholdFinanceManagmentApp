using HouseholdFinanceManagementApp.Data;
using HousholdFinanceManegementApp.DTOs.RecurringIncome;
using HousholdFinanceManegementApp.Models;
using HousholdFinanceManegementApp.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HousholdFinanceManegementApp.Services
{
    public class RecurringIncomeService : IRecurringIncomeService
    {
        private readonly ApplicationDbContext _context;
        private readonly IAccountAuthorizationService _authorizationService;

        public RecurringIncomeService(ApplicationDbContext context, IAccountAuthorizationService authorizationService)
        {
            _context = context;
            _authorizationService = authorizationService;
        }

        public async Task<RecurringIncomeDto> CreateAsync(int accountId, int userId, CreateRecurringIncomeDto dto)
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

            var recurringIncome = new RecurringIncome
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

            _context.RecurringIncomes.Add(recurringIncome);
            await _context.SaveChangesAsync();

            return await MapToDtoAsync(recurringIncome);
        }

        public async Task<IEnumerable<RecurringIncomeDto>> GetAllAsync(int accountId)
        {
            return await _context.RecurringIncomes
                .Where(r => r.FinancialAccountId == accountId)
                .OrderBy(r => r.NextRunDate)
                .Select(r => new RecurringIncomeDto
                {
                    Id = r.Id,
                    Amount = r.Amount,
                    Description = r.Description,
                    FinancialAccountId = r.FinancialAccountId,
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

        public async Task<RecurringIncomeDto?> GetByIdAsync(int accountId, int recurringIncomeId)
        {
            var recurringIncome = await _context.RecurringIncomes
                .SingleOrDefaultAsync(r =>
                    r.Id == recurringIncomeId &&
                    r.FinancialAccountId == accountId);

            if (recurringIncome is null)
                return null;

            return await MapToDtoAsync(recurringIncome);
        }

        public async Task UpdateAsync(int accountId, int recurringIncomeId, int userId, UpdateRecurringIncomeDto dto)
        {
            await _authorizationService.GetAuthorizedMemberAsync(accountId, userId,
                role => role != AccountRole.ReadOnly);

            var recurringIncome = await _context.RecurringIncomes
                .SingleOrDefaultAsync(r => r.Id == recurringIncomeId && r.FinancialAccountId == accountId);

            if (recurringIncome is null)
                throw new Exception("The recurring income does not exist");

            if (dto.CategoryId is not null)
            {
                var categoryExists = await _context.Categories
                    .AnyAsync(c => c.Id == dto.CategoryId && c.FinancialAccountId == accountId);

                if (!categoryExists)
                    throw new Exception("Selected category does not exist");
            }

            recurringIncome.Amount = dto.Amount;
            recurringIncome.Description = dto.Description;
            recurringIncome.CategoryId = dto.CategoryId;
            recurringIncome.Frequency = dto.Frequency;
            recurringIncome.Interval = dto.Interval;
            recurringIncome.EndDate = dto.EndDate;
            recurringIncome.IsActive = dto.IsActive;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int accountId, int recurringIncomeId, int userId)
        {
            await _authorizationService.GetAuthorizedMemberAsync(accountId, userId,
                role => role != AccountRole.ReadOnly);

            var recurringIncome = await _context.RecurringIncomes
                .SingleOrDefaultAsync(r => r.Id == recurringIncomeId && r.FinancialAccountId == accountId);

            if (recurringIncome is null)
                throw new Exception("The recurring income does not exist");

            _context.RecurringIncomes.Remove(recurringIncome);
            await _context.SaveChangesAsync();
        }

        private async Task<RecurringIncomeDto> MapToDtoAsync(RecurringIncome recurringIncome)
        {
            var categoryName = recurringIncome.CategoryId.HasValue
                ? await _context.Categories
                    .Where(c => c.Id == recurringIncome.CategoryId)
                    .Select(c => c.Name)
                    .FirstOrDefaultAsync()
                : null;

            return new RecurringIncomeDto
            {
                Id = recurringIncome.Id,
                Amount = recurringIncome.Amount,
                Description = recurringIncome.Description,
                FinancialAccountId = recurringIncome.FinancialAccountId,
                CategoryId = recurringIncome.CategoryId,
                CategoryName = categoryName,
                Frequency = recurringIncome.Frequency,
                Interval = recurringIncome.Interval,
                StartDate = recurringIncome.StartDate,
                EndDate = recurringIncome.EndDate,
                NextRunDate = recurringIncome.NextRunDate,
                IsActive = recurringIncome.IsActive
            };
        }
    }
}
