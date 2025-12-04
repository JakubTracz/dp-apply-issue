using Microsoft.EntityFrameworkCore;

namespace WebApplication3;

public sealed class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
        
    }
}