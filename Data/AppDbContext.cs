using Microsoft.EntityFrameworkCore;
using AmirsShop.Models;

namespace AmirsShop.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();

    public DbSet<Product> Products => Set<Product>();

    public DbSet<Order> Orders => Set<Order>();

    public DbSet<Comment> Comments => Set<Comment>();

    public DbSet<UploadedFile> Files => Set<UploadedFile>();
}