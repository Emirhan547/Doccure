using Doccure.OrderService.Entities;
using Microsoft.EntityFrameworkCore;

namespace Doccure.OrderService.Context;

public class OrderContext(DbContextOptions<OrderContext> options) : DbContext(options)
{
    public DbSet<Order> Orders => Set<Order>();

    public DbSet<OrderDetail> OrderDetails => Set<OrderDetail>();

    public DbSet<OrderOutboxMessage> OutboxMessages => Set<OrderOutboxMessage>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(order => order.OrderId);
            entity.Property(order => order.PatientName).HasMaxLength(200).IsRequired();
            entity.Property(order => order.BlockNo).HasMaxLength(50).IsRequired();
            entity.Property(order => order.FloorNo).HasMaxLength(50).IsRequired();
            entity.Property(order => order.RoomNo).HasMaxLength(50).IsRequired();
            entity.Property(order => order.Status).HasMaxLength(40).IsRequired();
            entity.Property(order => order.TotalPrice).HasPrecision(18, 2);
            entity.HasMany(order => order.OrderDetails)
                .WithOne(detail => detail.Order)
                .HasForeignKey(detail => detail.OrderId);
        });

        modelBuilder.Entity<OrderDetail>(entity =>
        {
            entity.HasKey(detail => detail.OrderDetailId);
            entity.Property(detail => detail.ProductName).HasMaxLength(250).IsRequired();
            entity.Property(detail => detail.UnitPrice).HasPrecision(18, 2);
            entity.Property(detail => detail.TotalPrice).HasPrecision(18, 2);
        });

        modelBuilder.Entity<OrderOutboxMessage>(entity =>
        {
            entity.ToTable("OutboxMessages");
            entity.HasKey(message => message.Id);
            entity.Property(message => message.EventType).HasMaxLength(512).IsRequired();
            entity.Property(message => message.Payload).IsRequired();
            entity.Property(message => message.LastError).HasMaxLength(4000);
            entity.HasIndex(message => new
            {
                message.ProcessedOnUtc,
                message.DeadLetteredOnUtc,
                message.NextAttemptOnUtc
            });
        });
    }
}
