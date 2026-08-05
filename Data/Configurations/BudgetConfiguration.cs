using HousholdFinanceManegementApp.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HousholdFinanceManegementApp.Data.Configurations
{
    public class BudgetConfiguration : IEntityTypeConfiguration<Budget>
    {
        public void Configure(EntityTypeBuilder<Budget> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.PlannedExpense)
                .HasPrecision(18, 2);
            builder.Property(x => x.PlannedIncome)
                .HasPrecision(18, 2);

            builder.HasOne(g => g.FinancialAccount)
                .WithMany(a => a.Budgets)
                .HasForeignKey(g => g.FinancialAccountId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
