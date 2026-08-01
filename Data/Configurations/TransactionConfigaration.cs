using HousholdFinanceManegementApp.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HousholdFinanceManegementApp.Data.Configurations
{
    public class TransactionConfiguration : IEntityTypeConfiguration<Transaction>
    {
        public void Configure(EntityTypeBuilder<Transaction> builder)
        {
            builder.UseTptMappingStrategy();

            builder.Property(x => x.Amount)
                .HasPrecision(18, 2);

            builder.HasOne(t => t.FinancialAccount)
            .WithMany(a => a.Transactions)
            .HasForeignKey(t => t.FinancialAccountId)
            .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
