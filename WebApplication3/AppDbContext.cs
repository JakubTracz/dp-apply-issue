using Microsoft.EntityFrameworkCore;

namespace WebApplication3;

public sealed class AppDbContext : DbContext
{
    public DbSet<Pet> Pets { get; set; }
    
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
        
    }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new PetsConfiguration());
        base.OnModelCreating(modelBuilder);
    }
}