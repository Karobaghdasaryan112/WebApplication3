using Microsoft.EntityFrameworkCore;
using WebApplication3.Data.Configurations;

namespace WebApplication3.Data.Context
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }
        public DbSet<Entities.Users> Users { get; set; }
        public DbSet<Entities.Orders> Orders { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(OrdersConfiguration).Assembly);
            base.OnModelCreating(modelBuilder);
        }
    }
}
