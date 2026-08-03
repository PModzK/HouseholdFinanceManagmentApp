namespace HousholdFinanceManegementApp.Models
{
    public class BudgetCategory
    {
        public int Id { get; set; }

        public int BudgetId { get; set; }

        public Budget Budget { get; set; } = null!;

        public int CategoryId { get; set; }

        public Category Category { get; set; } = null!;

        public decimal PlannedAmount { get; set; }
    }
}
