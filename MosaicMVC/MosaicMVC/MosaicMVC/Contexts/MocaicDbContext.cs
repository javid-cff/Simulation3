using Microsoft.EntityFrameworkCore;
using MosaicMVC.Models;

namespace MosaicMVC.Contexts
{
    public class MocaicDbContext : DbContext
    {
        public MocaicDbContext(DbContextOptions<MocaicDbContext> options) :base(options)
        {
            
        }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Position> Positions { get; set; }
    }
}
