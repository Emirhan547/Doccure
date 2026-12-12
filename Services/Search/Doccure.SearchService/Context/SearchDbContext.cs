using Doccure.SearchService.Entities;
using Microsoft.EntityFrameworkCore;

namespace Doccure.SearchService.Context;

public class SearchDbContext(DbContextOptions options):DbContext(options)
{
    public DbSet<Doctor> Doctors { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(SearchDbContext).Assembly);

        base.OnModelCreating(modelBuilder);
    }
}
