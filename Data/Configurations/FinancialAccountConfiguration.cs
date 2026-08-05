using HousholdFinanceManegementApp.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HousholdFinanceManegementApp.Data.Configurations;

public class FinancialAccountConfiguration : IEntityTypeConfiguration<FinancialAccount>
{
    public void Configure(EntityTypeBuilder<FinancialAccount> builder)
    {
        builder.ToTable("FinancialAccounts");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(x => x.Description)
            .HasMaxLength(500);

        builder.HasMany(x => x.Categories)
            .WithOne(x => x.FinancialAccount)
            .HasForeignKey(x => x.FinancialAccountId);

        builder.HasMany(x => x.Transactions)
            .WithOne(x => x.FinancialAccount)
            .HasForeignKey(x => x.FinancialAccountId);

        builder.HasMany(x => x.Goals)
            .WithOne(x => x.FinancialAccount)
            .HasForeignKey(x => x.FinancialAccountId);

        builder.HasMany(x => x.Budgets)
            .WithOne(x => x.FinancialAccount)
            .HasForeignKey(x => x.FinancialAccountId);
    }
}