/*
    Imagine this is a very old monolith where it was initially designed by mistake to generate ticket numbers in a single-threaded way.
    You cannot change the sequential id implementation because it is used in many places in the monolith and everything would break.
    How would you increase the scability and the throughput capacity of this endpoint?
*/

using Microsoft.EntityFrameworkCore;
using Scability.Data;
using Scability.Models;
using Scalability.Endpoints;
using Scalability.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddScoped<ITicketService, TicketService>();
builder.Services.AddMemoryCache();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseInMemoryDatabase("MemoryDB"));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.ConfigureTicketEndpoints();

await SeedDatabaseAsync(app);

app.Run();

static async Task SeedDatabaseAsync(WebApplication app)
{
    var scope = app.Services.CreateScope();
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    
    IEnumerable<Ticket> generatedTickets = Enumerable.Range(0, 100_000).Select(i => new Ticket
    {
        Number = i + 1
    });
    
    dbContext.Tickets.AddRange(generatedTickets);
    
    await dbContext.SaveChangesAsync();
}