using Microsoft.EntityFrameworkCore;

namespace WebApplication3;

public class PetsConfiguration : IEntityTypeConfiguration<Pet>
{
    public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Pet> builder)
    {
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Name).IsRequired().HasMaxLength(100);
        builder.Property(p => p.Age).IsRequired();
    }
}