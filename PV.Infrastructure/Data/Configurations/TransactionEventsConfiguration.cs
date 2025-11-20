using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PV.Domain.Entities;

namespace PV.Infrastructure.Data.Configurations;

public class TransactionEventsConfiguration : IEntityTypeConfiguration<TransactionEvent>
{
    public void Configure(EntityTypeBuilder<TransactionEvent> builder)
    {
        builder.ToTable("transaction_events");
        builder.HasKey(te => te.Id);

        builder.Property(te => te.Id)
               .HasColumnName("id")
               .HasDefaultValueSql("NEWID()");

        builder.Property(te => te.TransactionId)
               .HasColumnName("transaction_id")
               .IsRequired();

        builder.Property(te => te.EventType)
               .HasColumnName("event_type")
               .HasMaxLength(100)
               .IsRequired();

        builder.Property(te => te.EventData)
               .HasColumnName("event_data");

        builder.Property(te => te.CreatedAt)
               .HasColumnName("created_at")
               .IsRequired();

        builder.HasOne(te => te.Transaction)
               .WithMany(t => t.TransactionEvents)
               .HasForeignKey(te => te.TransactionId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}
