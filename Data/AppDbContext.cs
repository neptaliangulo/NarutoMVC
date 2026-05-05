using NarutoMVC.Models;
using Microsoft.EntityFrameworkCore;

namespace NarutoMVC.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Favorite> Favorites { get; set; }
    }
}