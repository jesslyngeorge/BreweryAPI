using Microsoft.EntityFrameworkCore;
using BreweryAPI.Models;

namespace BreweryAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Brewery> Breweries { get; set; }
    }
}