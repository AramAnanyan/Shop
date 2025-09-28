using Microsoft.EntityFrameworkCore;

namespace Repository.Entities;

public sealed class Product
{
    public long Id { get; set; }
    public string Name { get; set; }
    public decimal Price { get; set; }

    public ICollection<ProductCategory> Categories { get; set; }
}


public static class ProductEfConfig
{
    public static void AddProduct(this ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>(option =>
        {
            option.Property(x => x.Name)
                .HasMaxLength(50)
                .IsRequired();
        });
    }
}