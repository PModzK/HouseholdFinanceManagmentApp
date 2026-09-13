using HouseholdFinanceManagementApp.Data;
using HousholdFinanceManegementApp.Models;
using HousholdFinanceManegementApp.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HousholdFinanceManegementApp.Services
{
    public class RecurringTransactionGenerationService : IRecurringTransactionGenerationService
    {
        private readonly ApplicationDbContext _context;

        public RecurringTransactionGenerationService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task GenerateDueTransactionsAsync()
        {
            var due = await _context.Set<RecurringTransaction>()
                .Where(r => r.IsActive && r.NextRunDate <= DateTime.UtcNow)
                .ToListAsync();

            foreach (var rule in due)
            {
                var transaction = rule.CreateTransactionInstance();

                transaction.Amount = rule.Amount;
                transaction.Description = rule.Description;
                transaction.TransactionDate = rule.NextRunDate!.Value;
                transaction.FinancialAccountId = rule.FinancialAccountId;
                transaction.CreatedByUserId = rule.CreatedByUserId;
                transaction.CategoryId = rule.CategoryId;
                transaction.RecurringTransactionId = rule.Id;

                _context.Transactions.Add(transaction);

                rule.NextRunDate = CalculateNextRunDate(rule);
                if (rule.EndDate.HasValue && rule.NextRunDate > rule.EndDate)
                    rule.IsActive = false;
            }

            await _context.SaveChangesAsync();
        }

        private static DateTime CalculateNextRunDate(RecurringTransaction rule)
        {
            var current = rule.NextRunDate!.Value;
            return rule.Frequency switch
            {
                RecurrenceFrequency.Daily => current.AddDays(rule.Interval),
                RecurrenceFrequency.Weekly => current.AddDays(7 * rule.Interval),
                RecurrenceFrequency.Monthly => current.AddMonths(rule.Interval),
                RecurrenceFrequency.Yearly => current.AddYears(rule.Interval),
                _ => throw new ArgumentOutOfRangeException()
            };
        }
    }
}
