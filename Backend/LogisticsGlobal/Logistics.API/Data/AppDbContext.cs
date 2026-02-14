using Logistics.API.Models;
using Microsoft.EntityFrameworkCore;

namespace Logistics.API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Tariff> Tariffs { get; set; }
        public DbSet<Order> Orders { get; set; }
    }
}