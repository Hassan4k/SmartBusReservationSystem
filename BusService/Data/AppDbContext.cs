using Microsoft.EntityFrameworkCore;
using BusService.Models;

namespace BusService.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Bus> Buses { get; set; }
    }
}