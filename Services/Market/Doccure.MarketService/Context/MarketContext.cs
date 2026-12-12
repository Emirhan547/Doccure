using Doccure.MarketService.Entities;
using Microsoft.EntityFrameworkCore;

namespace Doccure.MarketService.Context
{
    public class MarketContext(DbContextOptions options):DbContext(options)
    {
        public DbSet<Product> Products { get; set; }
    }
}
