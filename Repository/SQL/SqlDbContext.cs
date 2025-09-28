using Microsoft.EntityFrameworkCore;
using Repository.Entities;

namespace Repository.SQL;

public class SqlDbContext : DbContext
{
    public SqlDbContext(DbContextOptions<SqlDbContext> options)
        : base(options) { }

    public DbSet<Product> Products { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<ProductCategory> ProductCategories { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.AddProduct();
        modelBuilder.AddCategory();
        modelBuilder.AddProductCategory();
    }
}
