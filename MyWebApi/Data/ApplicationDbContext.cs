using Microsoft.EntityFrameworkCore;
using MyWebApi.Model;


namespace MyWebApi.Data
{
    public class ApplicationDbContext : DbContext
        {
            public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
            {
            }
            public DbSet<User> Users { get; set; }
        }
}
