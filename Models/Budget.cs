namespace HousholdFinanceManegementApp.Models
{
    public class Budget
    {
        public int Id { get; set; }

        public int FinancialAccountId { get; set; }

        public FinancialAccount FinancialAccount { get; set; } = null!;

        public int Year { get; set; }

        public int Month { get; set; }

        public decimal PlannedIncome { get; set; }

        public decimal PlannedExpense { get; set; }

        public ICollection<BudgetCategory> Categories { get; set; } = [];
    }
}
