using Microsoft.EntityFrameworkCore;
using ShoppingListAPI.Models;

namespace ShoppingListAPI.Data;

public class ShoppingListContext : DbContext
{
    public ShoppingListContext(DbContextOptions<ShoppingListContext> options)
        : base(options)
    {
    }

    public DbSet<ShopList> ShopList => Set<ShopList>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<ShopList>()
            .Property(list => list.Budget)
            .HasPrecision(18, 2);

        modelBuilder.Entity<ShopList>()
            .HasIndex(list => list.Description)
            .IsUnique();
    }
}