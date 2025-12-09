using Azure.Identity;
using Azure.Storage.Blobs;
using Bogus;
using JasperFx.CodeGeneration;
using JasperFx.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Azure;
using WebApplication3;
using Wolverine;
using Wolverine.EntityFrameworkCore;
using Wolverine.ErrorHandling;
using Wolverine.SqlServer;

var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")!;
// builder.Host.UseWolverine(c =>
// {
//     c.CodeGeneration.TypeLoadMode = TypeLoadMode.Dynamic;
//     c.PersistMessagesWithSqlServer(connectionString, "wolverine");
//     c.Policies.UseDurableLocalQueues();
//     c.Durability.KeepAfterMessageHandling = 3.Days();
//     c.Policies.OnAnyException()
//         .ScheduleRetry(5.Seconds(), 10.Seconds(), 30.Seconds());
//     c.UseEntityFrameworkCoreTransactions();
// });
var services = builder.Services;
services.AddOpenApi();
// services.AddDbContextWithWolverineIntegration<AppDbContext>(c =>
// {
//     c.UseSqlServer(connectionString);
// });
services.AddDbContextFactory<AppDbContext>(o =>
{
    o.UseSqlServer(connectionString);
});
    
services.AddAzureClients(c =>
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
app.MapGet("/create-pet", async (IMessageBus bus) =>
{
    var pet = await bus.InvokeAsync<Pet>(new PetCommand());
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