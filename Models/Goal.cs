using Microsoft.Identity.Client;

namespace HousholdFinanceManegementApp.Models
{
    public class Goal
    {
        public int Id { get; set;}
        public string Name { get; set;} = string.Empty;
        public string? Description {  get; set;}
        public decimal TargetAmount { get; set;}
        public int FinancialAccountId { get; set; }
        public FinancialAccount FinancialAccount { get; set; } = null!;
        public ICollection<Expense> Expenses { get; protected set; }
    }
}
