using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PV.Domain.Entities;

namespace PV.Infrastructure.Data.Configurations;

public class TransactionTypesConfiguration : IEntityTypeConfiguration<TransactionType>
{
    public void Configure(EntityTypeBuilder<TransactionType> builder)
    {
        builder.ToTable("transaction_types");
        builder.HasKey(t => t.Id);
        builder.Property(t => t.Id).HasColumnType("int").ValueGeneratedNever();
        builder.Property(t => t.Name).HasMaxLength(100).IsRequired();

        builder.HasData(
            new { Id = 1, Name = "credit" },
            new { Id = 2, Name = "debit" },
            new { Id = 3, Name = "reserve" },
            new { Id = 4, Name = "capture" },
            new { Id = 5, Name = "reversal" },
            new { Id = 6, Name = "transfer" }
        );
    }
}