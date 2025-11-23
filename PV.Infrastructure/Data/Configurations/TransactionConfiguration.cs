using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PV.Domain.Entities;
using PV.Domain.Enums;
using PV.Domain.ValueObjects;

namespace PV.Infrastructure.Data.Configurations;

public class TransactionConfiguration : IEntityTypeConfiguration<Transaction>
{
    public void Configure(EntityTypeBuilder<Transaction> builder)
    {
        builder.ToTable("Transactions");

        builder.HasKey(t => t.Id);

        builder.Property(t => t.Id)
            .HasColumnName("id")
            .IsRequired();

        builder.Property(t => t.ReferenceId)
            .HasColumnName("reference_id")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(t => t.AccountId)
            .HasColumnName("account_id")
            .IsRequired();

        builder.Property(t => t.TransactionTypeId)
            .HasColumnName("transaction_type_id")
            .IsRequired();

        builder.OwnsOne(t => t.Amount, amount =>
        {
            amount.Property(m => m.Amount)
                .HasColumnName("amount")
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            amount.Property(m => m.Currency)
                .HasColumnName("currency")
                .HasMaxLength(3)
                .IsRequired()
                .HasConversion(
                    c => c.Code,
                    code => Currency.FromCode(code)
                );
        });

        builder.Property(t => t.Status)
            .HasColumnName("status")
            .HasMaxLength(20)
            .HasConversion(
                v => v.ToString().ToLowerInvariant(),
                v => Enum.Parse<TransactionStatus>(v, true))
            .IsRequired();

        builder.Property(t => t.ErrorMessage)
            .HasColumnName("error_message")
            .HasMaxLength(500);

        builder.Property(t => t.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired();

        builder.Property(t => t.Retrys)
            .HasColumnName("retrys")
            .IsRequired();

        builder.HasOne(t => t.Account)
            .WithMany(a => a.Transactions)
            .HasForeignKey(t => t.AccountId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(t => t.TransactionType)
            .WithMany(tt => tt.Transactions)
            .HasForeignKey(t => t.TransactionTypeId)
            .HasConstraintName("FK_Transactions_TransactionTypes_TransactionTypeId")
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(t => t.TransactionEvents)
            .WithOne(e => e.Transaction)
            .HasForeignKey(e => e.TransactionId);

        builder.HasIndex(t => t.ReferenceId)
            .IsUnique();
    }
}