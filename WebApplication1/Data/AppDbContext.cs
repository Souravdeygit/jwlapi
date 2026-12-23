using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.SqlServer;
using WebApplication1.Model;

namespace WebApplication1.Data
{
    public class AppDbContext:DbContext
    {
       
             public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }
        // Define DbSets for your entities
        public DbSet<Product> Products { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<JewelleryCosting> JewelleryCostings { get; set; }
        public DbSet<JewelleryCostingItem> JewelleryCostingItems { get; set; }
        public DbSet<Stone> Stones { get; set; }
        public DbSet<AppUser> Users { get; set; }
        public DbSet<UserProfile> UserProfiles { get; set; }

    }
    }

