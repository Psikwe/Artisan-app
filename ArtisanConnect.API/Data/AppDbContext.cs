using Microsoft.EntityFrameworkCore;
using ArtisanConnect.API.Models;

namespace ArtisanConnect.API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Artisan> Artisans { get; set; }
        //public DbSet<Job> Jobs { get; set; }
        //public DbSet<Rating> Ratings { get; set; }
        //public DbSet<RefreshToken> RefreshTokens { get; set; }
    }
}
