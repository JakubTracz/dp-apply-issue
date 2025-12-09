using Bogus;
using Microsoft.EntityFrameworkCore;
using Wolverine.EntityFrameworkCore;

namespace WebApplication3;

public sealed class PetCommandHandler
{
    private readonly IDbContextFactory<AppDbContext> _factory;
    private readonly IDbContextOutbox _outbox;

    public PetCommandHandler(IDbContextFactory<AppDbContext> factory, IDbContextOutbox outbox)
    {
        _factory = factory;
        _outbox = outbox;
    }
    
    public async Task<Pet> Handle(PetCommand command)
    {
        await using var context = await _factory.CreateDbContextAsync();
        _outbox.Enroll(context);
        var pet = new Pet
        {
            Name = new Faker().Name.FirstName(),
            Age = new Random().Next(1, 15),
            NumberOfToys = new Random().Next(0, 10)
        };
        context.Pets.Add(pet);
        await _outbox.SaveChangesAndFlushMessagesAsync();
        return pet;
    }
}