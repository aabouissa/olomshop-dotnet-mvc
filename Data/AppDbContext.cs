using Microsoft.EntityFrameworkCore;
using OlomShop.Models;

namespace OlomShop.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options){ }

    public DbSet<Product> Products => Set<Product>();
    
}