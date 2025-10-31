using Microsoft.EntityFrameworkCore;
using tp_A16Cars.Models;

namespace tp_A16Cars.Data
{
    public class CarDbContext : DbContext
    {

        public CarDbContext(DbContextOptions<CarDbContext> options) : base(options) { }

        public DbSet<Car> Cars { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Car>().ToTable("Cars"); // Match existing table name
            modelBuilder.Entity<Car>().Property(c => c.Price).HasColumnType("decimal(18,2)");
        }
    }
}
