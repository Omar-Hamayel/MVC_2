using Microsoft.EntityFrameworkCore;
using WebApplication1.Models;

namespace Session1.Data
{
    public class ApplicationDbContext : DbContext

    {

        public DbSet<Category> Categories { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);

            optionsBuilder.UseSqlServer("Server=.;Database=MVC12;Trusted_Connection=True;TrustServerCertificate=True");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Tariq 1" , Description = "Tariq 1" },
                new Category { Id = 2, Name = "Tariq 2" , Description = "Tariq 2" },
                new Category { Id = 3, Name = "Tariq 3" , Description = "Tariq 3" }
                );
        }

    }
}