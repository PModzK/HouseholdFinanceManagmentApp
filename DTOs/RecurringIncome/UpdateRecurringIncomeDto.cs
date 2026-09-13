using HousholdFinanceManegementApp.Models;
using System.ComponentModel.DataAnnotations;

namespace HousholdFinanceManegementApp.DTOs.RecurringIncome
{
    public class UpdateRecurringIncomeDto
    {
        [Required]
        public decimal Amount { get; set; }

        [MaxLength(500)]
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
