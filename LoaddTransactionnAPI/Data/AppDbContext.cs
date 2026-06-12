using Microsoft.EntityFrameworkCore;
using LoadTransactionAPI.Models;

namespace LoadTransactionAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Load> transjason { get; set; }
    }
}