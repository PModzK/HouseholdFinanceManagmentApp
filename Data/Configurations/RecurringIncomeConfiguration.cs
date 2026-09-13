using HousholdFinanceManegementApp.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HousholdFinanceManegementApp.Data.Configurations
{
    public class RecurringIncomeConfiguration : IEntityTypeConfiguration<RecurringIncome>
    {
        public void Configure(EntityTypeBuilder<RecurringIncome> builder)
            => builder.ToTable("RecurringIncomes");
    }
}
