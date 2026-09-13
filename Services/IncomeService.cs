 using HouseholdFinanceManagementApp.Data;
using HousholdFinanceManegementApp.DTOs.Expense;
using HousholdFinanceManegementApp.DTOs.FinancialAccount;
using HousholdFinanceManegementApp.DTOs.Income;
using HousholdFinanceManegementApp.Models;
using HousholdFinanceManegementApp.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;

namespace HousholdFinanceManegementApp.Services
{
    public class IncomeService : IIncomeService
    {
        private readonly ApplicationDbContext _context;
        private readonly IAccountAuthorizationService _authorizationService;

        public IncomeService(ApplicationDbContext context, IAccountAuthorizationService authorizationService)
        {
            _context = context;
            _authorizationService = authorizationService;
        }

        public async Task<IncomeDto> CreateAsync(int accountId, int userId, CreateIncomeDto dto)
        {
            await _authorizationService.GetAuthorizedMemberAsync(accountId, userId,
                role => role != AccountRole.ReadOnly);

            var income = new Income
            {
                Amount = dto.Amount,
                Description = dto.Description,
                TransactionDate = dto.TransactionDate,
                CategoryId = dto.CategoryId,
                FinancialAccountId = accountId,
                CreatedByUserId = userId
            };

            _context.Incomes.Add(income);
            await _context.SaveChangesAsync();

            return new IncomeDto
            {
                Id = income.Id,
                Amount = income.Amount,
                Description = income.Description,
                TransactionDate = income.TransactionDate,
                CategoryId = income.CategoryId
            };
        }

        public async Task<IEnumerable<IncomeDto>> GetAllAsync(int accountId)
        {
            return await _context.Incomes
                .Where(i => i.FinancialAccountId == accountId)
                .OrderByDescending(i => i.TransactionDate)
                .Select(i => new IncomeDto
                {
                    Id = i.Id,
                    Amount = i.Amount,
                    Description = i.Description,
                    TransactionDate = i.TransactionDate,
                    CategoryId = i.CategoryId
                })
                .ToListAsync();
        }

        public async Task<IncomeDto?> GetByIdAsync(int accountId, int incomeId)
        {
            var income = await _context.Incomes
                .SingleOrDefaultAsync(i =>
                    i.Id == incomeId &&
                    i.FinancialAccountId == accountId);

            if (income is null)
                return null;

            return new IncomeDto
            {
                Id = income.Id,
                Amount = income.Amount,
                Description = income.Description,
                TransactionDate = income.TransactionDate,
                CategoryId = income.CategoryId
            };
        }

        public async Task UpdateAsync(int accountId, int incomeId, int userId, UpdateIncomeDto dto)
        {
            await _authorizationService.GetAuthorizedMemberAsync(accountId, userId,
                role => role != AccountRole.ReadOnly);

            var income = await _context.Incomes
                .SingleOrDefaultAsync(i => i.Id == incomeId && i.FinancialAccountId == accountId);

            if (income is null)
                throw new Exception("The income does not exist");

            income.Amount = dto.Amount;
            income.Description = dto.Description;
            income.TransactionDate = dto.TransactionDate;
            income.CategoryId = dto.CategoryId;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int accountId, int incomeId, int userId)
        {
            await _authorizationService.GetAuthorizedMemberAsync(accountId, userId,
                role => role != AccountRole.ReadOnly);

            var income = await _context.Incomes
                .SingleOrDefaultAsync(i => i.Id == incomeId && i.FinancialAccountId == accountId);

            if (income is null)
                throw new Exception("The income does not exist");

            _context.Incomes.Remove(income);
            await _context.SaveChangesAsync();
        }

    }
}
