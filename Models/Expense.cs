using System.ComponentModel;

namespace HousholdFinanceManegementApp.Models
{
    public class Expense : Transaction
    {
        public int? CategoryId { get; set; }
        public Category? Category { get; set; }
        public int? GoalId { get; set; }
        public Goal? Goal { get; set; }
    }
}
