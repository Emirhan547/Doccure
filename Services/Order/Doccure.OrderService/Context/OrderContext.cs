using Doccure.OrderService.Entities;
using Microsoft.EntityFrameworkCore;

namespace Doccure.OrderService.Context;

public class OrderContext(DbContextOptions<OrderContext> options):DbContext(options)
{
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderDetail> OrderDetails { get; set; }
}
