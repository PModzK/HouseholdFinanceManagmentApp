namespace HousholdFinanceManegementApp.Models
{
    public abstract class Transaction
    {
        public int Id { get; set; }
        public decimal Amount { get; set; }

        public string? Description { get; set; } = String.Empty;

        public DateTime TransactionDate { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public int FinancialAccountId { get; set; }
        public FinancialAccount FinancialAccount { get; set; } = null!;

        public int CreatedByUserId { get; set; }
        public User CreatedByUser { get; set; } = null!;

        public int? CategoryId { get; set; }
        public Category? Category { get; set; }

        public int? RecurringTransactionId { get; set; }
        public RecurringTransaction? RecurringTransaction { get; set; }
    }
}
