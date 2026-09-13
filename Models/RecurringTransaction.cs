namespace HousholdFinanceManegementApp.Models
{
    public abstract class RecurringTransaction
    {
        public int Id { get; set; }
        public decimal Amount { get; set; }
        public string? Description { get; set; }

        public int FinancialAccountId { get; set; }
        public FinancialAccount FinancialAccount { get; set; } = null!;

        public int CreatedByUserId { get; set; }
        public User CreatedByUser { get; set; } = null!;

        public int? CategoryId { get; set; }
        public Category? Category { get; set; }

        public RecurrenceFrequency Frequency { get; set; }
        public int Interval { get; set; } = 1; // every N frequency units (e.g. every 2 weeks)

        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public DateTime? NextRunDate { get; set; }

        public bool IsActive { get; set; } = true;

        public ICollection<Transaction> GeneratedTransactions { get; set; } = [];

        public abstract Transaction CreateTransactionInstance();
    }

    public enum RecurrenceFrequency { Daily, Weekly, Monthly, Yearly }
}
