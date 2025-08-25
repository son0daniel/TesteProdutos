using Microsoft.EntityFrameworkCore;
using Produtos.Models.Entities;

namespace Produtos.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {

        }

        public DbSet<Product> Products { get; set; }

        public DbSet<Category> Categories { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Product>().ToTable(p => p.HasCheckConstraint("CK_price", "price > 0"));
        }
    }
}
