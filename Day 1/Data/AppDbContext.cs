using Day_1.Model;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Day_1.Data
{
    public class AppDbContext:IdentityDbContext<AppUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> dbContextOptions) : base(dbContextOptions)
        {

        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Student>().HasKey(s => s.SSN);
            modelBuilder.Entity<Department>().Property(d => d.Id).UseIdentityColumn(10, 10);
            base.OnModelCreating(modelBuilder);
        }
            public DbSet<Student> Students { get; set; }
            public DbSet<Department> Departments { get; set; }
            public DbSet<RefreshToken> RefreshTokens { get; set; }

    }
}
