/*
    Imagine this is a very old monolith where it was initially designed by mistake to generate ticket numbers in a single-threaded way.
    You cannot change the sequential id implementation because it is used in many places in the monolith and everything would break.
    How would you increase the scability and the throughput capacity of this endpoint?
*/

using Microsoft.EntityFrameworkCore;
using Scability.Data;
using Scability.Models;

var builder = WebApplication.CreateBuilder(args);



builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer("YourConnectionStringHere"));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Informations
// 1. Performance does not matter initially
// 2. The database cannot be changed
app.MapGet("/api/ticket-number", async (AppDbContext context) =>
{    
    var highestTicketNumber = await context.Tickets.MaxAsync(x => x.Number);

    var newTicket = new Ticket
    {
        Number = highestTicketNumber + 1
    };

    context.Tickets.Add(newTicket);
    await context.SaveChangesAsync();

    return Results.Ok(newTicket.Number);
});

app.MapGet("/api/all-ticket-numbers", async () =>
{
    int clientSlaMilliseconds = 250;
    
    var results = await FetchAllTicketNumbers();    

    return Results.Ok(results);
});
static async Task<IEnumerable<Ticket>> FetchAllTicketNumbers()
{
    await Task.Delay(TimeSpan.FromMilliseconds(Random.Shared.Next(100, 2_500)));     
    var generatedTickets = Enumerable.Range(0, 10_000).Select(i => new Ticket
    {
        Id = i,
        Number = i + 1
    });

    /*
        Imagine a cache operation here that cannot be canceled after the request gets canceled
        _cacheService.Add(generatedTickets)    
    */

    return generatedTickets;
}

app.Run();