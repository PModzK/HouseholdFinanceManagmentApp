using HousholdFinanceManegementApp.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HousholdFinanceManegementApp.Data.Configurations
{
    public class GoalConfiguration : IEntityTypeConfiguration<Goal>
    {
        public void Configure(EntityTypeBuilder<Goal> builder)
        {
            builder.HasKey(g => g.Id);

            builder.Property(g => g.Name)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(g => g.Description)
                .HasMaxLength(500);

            builder.Property(g => g.TargetAmount)
                .HasPrecision(18, 2);

            builder.HasOne(g => g.FinancialAccount)
                .WithMany(a => a.Goals)
                .HasForeignKey(g => g.FinancialAccountId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(g => g.Expenses)
                .WithOne(e => e.Goal)
                .HasForeignKey(e => e.GoalId)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}
