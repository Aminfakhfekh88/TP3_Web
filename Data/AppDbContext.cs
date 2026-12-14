using Microsoft.EntityFrameworkCore;
using TP3_Web.Models;

namespace TP3_Web.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<CategoryVoiture> CategoryVoitures { get; set; }
        public DbSet<voiture> Voitures { get; set; }
    }
}
