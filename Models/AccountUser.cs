namespace HousholdFinanceManegementApp.Models
{
    public enum AccountRole
    {
        Owner,
        Administrator,
        Member,
        ReadOnly
    }

    public class AccountUser
    {
        public int UserId { get; set; }

        public User User { get; set; } = null!;

        public int FinancialAccountId { get; set; }

        public FinancialAccount FinancialAccount { get; set; } = null!;

        public string Nick { get; set; } = string.Empty;

        public AccountRole Role { get; set; }

        public DateTime JoinedAt { get; set; } = DateTime.UtcNow;
    }
}
