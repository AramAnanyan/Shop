using Microsoft.EntityFrameworkCore;

namespace Repository.Entities;

public sealed class ProductCategory
{
    public long Id { get; set; }

    public long ProductId { get; set; }
    public Product Product { get; set; }

    public long CategoryId { get; set; }
    public Category Category { get; set; }
}

public static class ProductCategoryEfConfig
{
    public static void AddProductCategory(this ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ProductCategory>(option =>
        {
            option.HasOne(x => x.Product)
            .WithMany(x => x.Categories)
            .HasForeignKey(x => x.ProductId);

            option.HasOne(x => x.Category)
                .WithMany(x => x.Products)
                .HasForeignKey(x => x.CategoryId);
        });
    }
}
