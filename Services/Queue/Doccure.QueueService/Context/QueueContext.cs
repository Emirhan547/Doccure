using Doccure.QueueService.Entities;
using Microsoft.EntityFrameworkCore;

namespace Doccure.QueueService.Context;

public class QueueContext(DbContextOptions options) : DbContext(options)
{
    public DbSet<PatientQueue> PatientQueues { get; set; }
}
