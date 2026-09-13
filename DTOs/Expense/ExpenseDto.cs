namespace HousholdFinanceManegementApp.DTOs.Expense
{
    public class ExpenseDto
    {
        public int Id { get; set; }
        public decimal Amount { get; set; }
        public string? Description { get; set; }
        public DateTime TransactionDate { get; set; }
        public int? CategoryId { get; set; }
        public int? GoalId { get; set; }
    }
}
