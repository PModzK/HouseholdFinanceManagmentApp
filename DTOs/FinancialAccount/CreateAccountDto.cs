namespace HousholdFinanceManegementApp.DTOs.FinancialAccount
{
    public class CreateAccountDto
    {
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }
    }
}
