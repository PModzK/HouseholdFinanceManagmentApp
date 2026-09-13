using HousholdFinanceManegementApp.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HousholdFinanceManegementApp.Data.Configurations
{
    public class RecurringTransactionConfiguration : IEntityTypeConfiguration<RecurringTransaction>
    {
        public void Configure(EntityTypeBuilder<RecurringTransaction> builder)
        {
            builder.HasKey(r => r.Id);

            builder.Property(r => r.Amount)
                .HasPrecision(18, 2);

            builder.Property(r => r.Description)
                .HasMaxLength(500);

            builder.HasOne(r => r.FinancialAccount)
                .WithMany(a => a.RecurringTransactions)
                .HasForeignKey(r => r.FinancialAccountId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(r => r.CreatedByUser)
                .WithMany()
                .HasForeignKey(r => r.CreatedByUserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(r => r.Category)
                .WithMany()
                .HasForeignKey(r => r.CategoryId)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}
