using HousholdFinanceManegementApp.Models;

namespace HousholdFinanceManegementApp.DTOs.Expense
{
    public class CreateExpenseDto
    {
        public decimal Amount { get; set; }
        public string Description { get; set; }
        public DateTime TransactionDate { get; set; }
        public int? CategoryId { get; set; }
        public int? GoalId { get; set; }
    }
}
