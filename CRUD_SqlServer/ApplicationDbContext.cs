using Microsoft.EntityFrameworkCore;

namespace CRUD_SqlServer
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
        }

        public DbSet<Ejemplo> Ejemplos { get; set; }

    }
}
