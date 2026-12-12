using Doccure.PharmacyService.Entities;
using Microsoft.EntityFrameworkCore;

namespace Doccure.PharmacyService.Context;


public class PharmacyContext(DbContextOptions<PharmacyContext> options):DbContext(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Medicine>().Property(x => x.UnitPrice).HasPrecision(18, 2);

        base.OnModelCreating(modelBuilder);

       
    }
    public DbSet<Medicine> Medicines { get; set; }  

    
}


