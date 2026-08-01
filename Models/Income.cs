namespace HousholdFinanceManegementApp.Models
{
    public class Income : Transaction
    {
        public int? CategoryId { get; set; }
        public Category? Category { get; set; }
    }
}
