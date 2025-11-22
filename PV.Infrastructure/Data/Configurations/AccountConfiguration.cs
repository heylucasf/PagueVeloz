using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PV.Domain.Entities;
using PV.Domain.Enums;
using PV.Domain.ValueObjects;

namespace PV.Infrastructure.Data.Configurations;

public class AccountConfiguration : IEntityTypeConfiguration<Account>
{
    public void Configure(EntityTypeBuilder<Account> builder)
    {
        builder.ToTable("Accounts");

        builder.HasKey(a => a.Id);

        builder.Property(a => a.Id)
            .HasColumnName("id")
            .IsRequired();

        builder.Property(a => a.ClientId)
            .HasColumnName("client_id")
            .IsRequired();

        builder.OwnsOne(a => a.Balance, balance =>
        {
            balance.Property(m => m.Amount)
                .HasColumnName("balance")
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            balance.Property(m => m.Currency)
                .HasColumnName("currency")
                .HasMaxLength(3)
                .IsRequired()
                .HasConversion(
                    c => c.Code,
                    code => Currency.FromCode(code)
                );
        });

        builder.OwnsOne(a => a.ReservedBalance, reserved =>
        {
            reserved.Property(m => m.Amount)
                .HasColumnName("reserved_balance")
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            reserved.Property(m => m.Currency)
                .HasColumnName("currency")
                .HasMaxLength(3)
                .IsRequired()
                .HasConversion(
                    c => c.Code,
                    code => Currency.FromCode(code)
                );
        });

        builder.OwnsOne(a => a.CreditLimit, credit =>
        {
            credit.Property(m => m.Amount)
                .HasColumnName("credit_limit")
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            credit.Property(m => m.Currency)
                .HasColumnName("currency")
                .HasMaxLength(3)
                .IsRequired()
                .HasConversion(
                    c => c.Code,
                    code => Currency.FromCode(code)
                );
        });

        builder.Property(a => a.Status)
            .HasColumnName("status")
            .HasMaxLength(20)
            .HasConversion(
                v => v.ToString().ToLowerInvariant(),
                v => Enum.Parse<AccountStatus>(v, true))
            .IsRequired();

        builder.Property(a => a.CreatedAt)
            .HasColumnName("create_at")
            .IsRequired();

        builder.Property(c => c.IsDeleted)
            .HasColumnName("is_deleted")
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(c => c.DeletedAt)
            .HasColumnName("deleted_at");

        builder.Property(a => a.RowVersion)
            .HasColumnName("RowVersion")
            .IsRowVersion();

        builder.HasOne(a => a.Client)
            .WithMany(c => c.Accounts)
            .HasForeignKey(a => a.ClientId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(a => a.Transactions)
            .WithOne(t => t.Account)
            .HasForeignKey(t => t.AccountId);
    }
}