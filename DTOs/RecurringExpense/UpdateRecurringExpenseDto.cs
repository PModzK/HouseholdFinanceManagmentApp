using HousholdFinanceManegementApp.Models;
using System.ComponentModel.DataAnnotations;

namespace HousholdFinanceManegementApp.DTOs.RecurringExpense
{
    public class UpdateRecurringExpenseDto
    {
        [Required]
        public decimal Amount { get; set; }

        [MaxLength(100)]
        public string? Description { get; set; }

        public int? CategoryId { get; set; }

        [Required]
        public RecurrenceFrequency Frequency { get; set; }

        [Range(1, int.MaxValue)]
        public int Interval { get; set; }

        public DateTime? EndDate { get; set; }

        public bool IsActive { get; set; }
    }
}
