using Microsoft.EntityFrameworkCore;
using WebApplication3;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddDbContext<AppDbContext>(c =>
{
    c.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.MapGet("/", () => "Hello from GitHub deploy!");
app.MapGet("/ef", async (AppDbContext context) =>
{
    var canConnectAsync = await context.Database.CanConnectAsync();
    
    if (!canConnectAsync)
    {
        return Results.BadRequest("Cannot connect to database");
    }
    
    await context.Database.MigrateAsync();
    return Results.Ok();
});

app.Run();