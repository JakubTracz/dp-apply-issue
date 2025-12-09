using Bogus;
using JasperFx;
using JasperFx.CodeGeneration;
using JasperFx.Core;
using Microsoft.EntityFrameworkCore;
using WebApplication3;
using Wolverine;
using Wolverine.EntityFrameworkCore;
using Wolverine.ErrorHandling;
using Wolverine.SqlServer;

var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")!;
builder.Host.UseWolverine(c =>
{
    c.CodeGeneration.TypeLoadMode = TypeLoadMode.Auto;
    c.PersistMessagesWithSqlServer(connectionString, "wolverine");
    c.Policies.UseDurableLocalQueues();
    c.Durability.KeepAfterMessageHandling = 3.Days();
    c.Policies.OnAnyException()
        .ScheduleRetry(5.Seconds(), 10.Seconds(), 30.Seconds());
    c.UseEntityFrameworkCoreTransactions();
    c.Discovery.IncludeAssembly(typeof(PetCommandHandler).Assembly);
});
var services = builder.Services;
services.AddOpenApi();
services.AddDbContextWithWolverineIntegration<AppDbContext>(c =>
{
    c.UseSqlServer(connectionString);
});
services.AddDbContextFactory<AppDbContext>(o =>
{
    o.UseSqlServer(connectionString);
});
var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.MapGet("/", () => "Hello from GitHub deploy!");
app.MapGet("/add", async (IMessageBus bus) =>
{
    var command = new CreatePetCommand(new Faker().Name.FirstName(), new Random().Next(1, 10));
    var pet = await bus.InvokeAsync<Pet>(command);
    return Results.Ok(pet);
});
app.MapGet("/pets", async (AppDbContext context) =>
{
    var pets = await context.Pets.ToListAsync();
    return Results.Ok(pets);
});

return await app.RunJasperFxCommands(args);