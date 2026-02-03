using Microsoft.EntityFrameworkCore;
using DairyManagementSystem.Models;

namespace DairyManagementSystem.Data
{
    public class DairyDbContext : DbContext
    {
        public DairyDbContext(DbContextOptions<DairyDbContext> options)
            : base(options)
        {
        }

        public DbSet<Farmer> Farmers { get; set; }
        public DbSet<MilkCollection> MilkCollections { get; set; }
    }
}
