using Furni.Models;
using Microsoft.EntityFrameworkCore;

namespace Furni.Contexts
{
    public class AppDBContext : DbContext
    {
        public DbSet <Product> Products { get; set; }

        public DbSet <Employee> Employees { get; set; }

        public DbSet<Blog> Blogs { get; set; }
        public AppDBContext(DbContextOptions<AppDBContext> options) : base(options)
        {

        }
    }
}
