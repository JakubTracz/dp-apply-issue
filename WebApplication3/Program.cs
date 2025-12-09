using Azure.Identity;
using Azure.Storage.Blobs;
using Bogus;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Azure;
using WebApplication3;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddDbContext<AppDbContext>(c =>
{
    c.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});
builder.Services.AddAzureClients(c =>
{
    if (builder.Environment.IsDevelopment())
    {
        c.AddBlobServiceClient("UseDevelopmentStorage=true");
        return;
    }
    
    var uri = new Uri(builder.Configuration["AzureBlobStorage:BlobServiceUri"]!);
    c.AddBlobServiceClient(uri, new DefaultAzureCredential());
});
var app = builder.Build();

// if (builder.Environment.IsDevelopment())
// {
//     using var scope = app.Services.CreateScope();
//     var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
//     db.Database.Migrate();
// }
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
    return Results.Ok("DB connected and migrated");
});
app.MapGet("/create-pet", async (AppDbContext context) =>
{
    var pet = new Pet
    {
        Id = Guid.NewGuid(),
        Name = new Faker().Name.FirstName(),
        Age = new Random().Next(1, 15),
        NumberOfToys = new Random().Next(1, 10)
    };
    
    await context.Pets.AddAsync(pet);
    await context.SaveChangesAsync();
   
    return Results.Ok(pet);
});
app.MapGet("/pets", async (AppDbContext context) =>
{
    var pets = await context.Pets.ToListAsync();
    return Results.Ok(pets);
});
app.MapGet("/blob", async (BlobServiceClient client) =>
{
    var list = new List<string>();
    
    await foreach (var container in client.GetBlobContainersAsync())
    {
        list.Add(container.Name);
    }
    
    return Results.Ok(list);
});

app.Run();