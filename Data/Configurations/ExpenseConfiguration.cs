using HousholdFinanceManegementApp.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HousholdFinanceManegementApp.Data.Configurations
{
    public class ExpenseConfiguration : IEntityTypeConfiguration<Expense>
    {
        public void Configure(EntityTypeBuilder<Expense> builder)
        {
            builder.Property(x => x.Amount)
                .HasPrecision(18, 2);

            builder.HasOne(x => x.Goal)
                .WithMany(g => g.Expenses)
                .HasForeignKey(x => x.GoalId)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}
