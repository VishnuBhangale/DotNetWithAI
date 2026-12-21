using Microsoft.EntityFrameworkCore;

namespace Demo1.DBContext
{
    public class CompanyContext:DbContext
    {
        public CompanyContext(DbContextOptions<CompanyContext> options) : base(options)
        {
        }
        public DbSet<Products> Products { get; set; }
    }
}
