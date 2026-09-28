using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Order.Domain.Entities;
using Order.Domain.ValueObjects;

namespace Order.Infrastructure.Persistence.Configurations;

public sealed class OrderConfiguration : IEntityTypeConfiguration<Order.Domain.Entities.Order>
{
    public void Configure(EntityTypeBuilder<Order.Domain.Entities.Order> builder)
    {
        builder.ToTable("Orders");
        builder.HasKey(o => o.Id);

        builder.Property(o => o.Id)
            .HasConversion(id => id.Value, value => new OrderId(value))
            .ValueGeneratedNever();

        builder.Property(o => o.CustomerId)
            .HasConversion(c => c.Value, value => new CustomerId(value));

        builder.Property(o => o.Status).HasConversion<string>().HasMaxLength(32);

        builder.Property(o => o.CreatedAtUtc);

        builder.Ignore(o => o.Total);
        builder.Ignore(o => o.DomainEvents);

        builder.HasMany<OrderLine>(o => (IEnumerable<OrderLine>)o.Lines)
            .WithOne()
            .HasForeignKey("OrderId")
            .IsRequired();

        builder.Navigation(o => o.Lines).HasField("_lines").UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
