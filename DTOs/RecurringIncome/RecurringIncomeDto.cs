using HousholdFinanceManegementApp.Models;

namespace HousholdFinanceManegementApp.DTOs.RecurringIncome
{
    public class RecurringIncomeDto
    {
        public int Id { get; set; }
        public decimal Amount { get; set; }
        public string? Description { get; set; }
        public int FinancialAccountId { get; set; }

        public int? CategoryId { get; set; }
        public string? CategoryName { get; set; }

        public RecurrenceFrequency Frequency { get; set; }
        public int Interval { get; set; }

        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public DateTime? NextRunDate { get; set; }

        public bool IsActive { get; set; }
    }
}
