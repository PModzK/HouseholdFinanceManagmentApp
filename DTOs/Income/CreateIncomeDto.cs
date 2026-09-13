namespace HousholdFinanceManegementApp.DTOs.Income
{
    public class CreateIncomeDto
    {
        public decimal Amount { get; set; }
        public string? Description { get; set; }
        public DateTime TransactionDate { get; set; }
        public int? CategoryId { get; set; }
    }
}
