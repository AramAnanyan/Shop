using Microsoft.EntityFrameworkCore;

namespace Repository.Entities;

public sealed class Category
{
    public long Id { get; set; }
    public string Name { get; set; }
    public ICollection<ProductCategory> Products { get; set; }
}


public static class CategoryEfConfig
{
    public static void AddCategory(this ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Category>(option =>
        {
            option.Property(x => x.Name)
                .HasMaxLength(50)
                .IsRequired();
        });
    }
}