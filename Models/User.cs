namespace HousholdFinanceManegementApp.Models
{
    public class User
    {
        public int Id { get; protected set; }
        public string Name { get; protected set; }
        public string Email { get; protected set; }
        public string PasswordHash { get; protected set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public ICollection<AccountUser> FinancialAccounts { get; protected set; } = [];
    }
}
