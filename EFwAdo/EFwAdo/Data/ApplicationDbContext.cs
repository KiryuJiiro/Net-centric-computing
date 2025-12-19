using EFwAdo.Models;
using Microsoft.EntityFrameworkCore;

namespace EFwAdo.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {

        }
        public DbSet<Employee> Employee { get; set; }
    }
}
