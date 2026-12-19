using Microsoft.EntityFrameworkCore;

namespace Kindergarten.DataAccess.Entity;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
        Database.EnsureCreated();
    }

    public DbSet<Teacher> Teachers { get; set; }
    public DbSet<PaidService> PaidServices { get; set; }
    public DbSet<Child> Children { get; set; }
    public DbSet<ServiceEnrollment> ServiceEnrollments { get; set; }
    public DbSet<Payment> Payments { get; set; }
}
