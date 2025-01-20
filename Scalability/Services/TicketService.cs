using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Scability.Data;
using Scability.Models;

namespace Scalability.Services;

public sealed class TicketService : ITicketService
{
    private const string ALL_TICKETS_REDIS_KEY = $"{nameof(Ticket)}:{nameof(FetchAllTicketsWithCacheLookup)}";
    private readonly IMemoryCache _memoryCache;
    private readonly AppDbContext _context;

    public TicketService(AppDbContext context, IMemoryCache memoryCache)
    {        
        _context = context;
        _memoryCache = memoryCache;
    }

    public async Task<int> GenerateTicketNumber(CancellationToken cancellationToken = default)
    {
        Ticket? highestTicketNumber = await _context.Tickets
            .OrderByDescending(x => x.Number)
            .FirstOrDefaultAsync(cancellationToken);

        Ticket newTicket = highestTicketNumber?.GetNextTicket()
            ?? new Ticket { Number = 1 };

        _context.Tickets.Add(newTicket);

        await _context.SaveChangesAsync(cancellationToken);

        return newTicket.Number;
    }

    public async Task<IEnumerable<int>> FetchAllTicketNumbers(CancellationToken cancellationToken = default)
    {
        int clientSlaMilliseconds = 250;

        IEnumerable<Ticket> tickets = await FetchAllTicketsWithCacheLookup(cancellationToken);
        return tickets.Select(ticket => ticket.Number);
    }

    private async Task<IEnumerable<Ticket>> FetchAllTicketsWithCacheLookup(CancellationToken cancellationToken = default)
    {
        IEnumerable<Ticket>? tickets = _memoryCache.Get<IEnumerable<Ticket>>(ALL_TICKETS_REDIS_KEY);
        if (tickets?.Count() > 0)
        {
            return tickets;
        }

        IEnumerable<Ticket> generatedTickets = await GetAllTicketsWithSimulatedDelay(cancellationToken);

        _memoryCache.Set(ALL_TICKETS_REDIS_KEY, generatedTickets);

        return generatedTickets;
    }
    
    private async Task<IEnumerable<Ticket>> GetAllTicketsWithSimulatedDelay(CancellationToken cancellationToken = default)
    {
        await Task.Delay(TimeSpan.FromMilliseconds(Random.Shared.Next(100, 2_500)), cancellationToken);
        var generatedTickets = await _context.Tickets.ToListAsync(cancellationToken);
        return generatedTickets;
    }
}
