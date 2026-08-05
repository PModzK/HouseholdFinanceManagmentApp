using HousholdFinanceManegementApp.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HousholdFinanceManegementApp.Data.Configurations;

public class AccountUserConfiguration : IEntityTypeConfiguration<AccountUser>
{
    public void Configure(EntityTypeBuilder<AccountUser> builder)
    {
        builder.HasKey(x => new
        {
            x.UserId,
            x.FinancialAccountId,
        });

        builder.HasOne(x => x.User)
            .WithMany(x => x.FinancialAccounts)
            .HasForeignKey(x => x.UserId);

        builder.HasOne(x => x.FinancialAccount)
            .WithMany(x => x.Users)
            .HasForeignKey(x => x.FinancialAccountId);

        builder.Property(x => x.Role)
            .HasConversion<string>();

        builder.Property(x => x.Nick)
                .HasMaxLength(50);

    }
}