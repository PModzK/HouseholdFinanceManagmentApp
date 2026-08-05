namespace HousholdFinanceManegementApp.Models
{
    namespace HousholdFinanceManegementApp.Models
    {
        public class FinancialAccount
        {
            public int Id { get; set; }
            public string Name { get; set; } = string.Empty;
            public string? Description { get; set; }
            public ICollection<Transaction> Transactions { get; set; } = [];
            public ICollection<AccountUser> Users { get; set; } = [];
            public ICollection<Goal> Goals { get; set; } = [];
            public ICollection<Category> Categories { get; set; } = [];
            public ICollection<Budget> Budgets { get; set; } = [];
        }
    }

}
