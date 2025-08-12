using Microsoft.EntityFrameworkCore;
using s.Models;

namespace stamps_system.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<ApplicationUser> Users => Set<ApplicationUser>();

        public DbSet<Department> Departments => Set<Department>();
        public DbSet<Section> Sections => Set<Section>();
        public DbSet<Unit> Units => Set<Unit>();
        public DbSet<StampRequest> StampRequests { get; set; }
    }
}
