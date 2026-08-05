using HousholdFinanceManegementApp.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HousholdFinanceManegementApp.Data.Configurations
{
    public class BudgetCategoryConfiguration : IEntityTypeConfiguration<BudgetCategory>
    {
        public void Configure(EntityTypeBuilder<BudgetCategory> builder)
        {
            builder.HasKey(x => new
            {
                x.BudgetId,
                x.CategoryId,
            });

            builder.HasOne(x => x.Budget)
                .WithMany(x => x.Categories)
                .HasForeignKey(x => x.BudgetId);

            builder.HasOne(x => x.Category)
                .WithMany(x => x.Budgets)
                .HasForeignKey(x => x.CategoryId);

            builder.Property(x => x.PlannedAmount)
                .HasPrecision(18, 2);
        }
    }
}
