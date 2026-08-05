namespace HousholdFinanceManegementApp.Models
{
    public class FinancialAccount
    {
        public int Id { get; protected set; }
        public string Name { get; protected set; } 
        public string? Description { get; protected set; }
        public ICollection<Transaction> Transactions { get; set; } = [];
        public ICollection<AccountUser> Users { get; protected set; } = [];
        public ICollection<Goal> Goals { get; protected set; } = [];
        public ICollection<Category> Categories { get; protected set; } = [];
        public ICollection<Budget> Budgets { get; protected set; } = [];
    }
}
