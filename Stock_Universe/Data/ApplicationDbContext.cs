using Microsoft.EntityFrameworkCore;
using Stock_Universe.Models;

namespace Stock_Universe.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }
        public DbSet<Stock> Stocks { get; set; }
    }
}
