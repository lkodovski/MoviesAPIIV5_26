using Microsoft.EntityFrameworkCore;
using MoviesAPIIV5.Models;

namespace MoviesAPIIV5.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {

        }

        public DbSet<Category> Categories { get; set; }

    }
}
