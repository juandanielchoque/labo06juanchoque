using Microsoft.EntityFrameworkCore;
using LAB06_juanchoque.Models;

namespace LAB06_juanchoque.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }

    }
}