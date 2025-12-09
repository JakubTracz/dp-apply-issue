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

public class PetsConfiguration : IEntityTypeConfiguration<Pet>
{
    public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Pet> builder)
    {
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Name).IsRequired().HasMaxLength(100);
        builder.Property(p => p.Age).IsRequired();
        builder.Property(p => p.NumberOfToys).IsRequired();
    }
}