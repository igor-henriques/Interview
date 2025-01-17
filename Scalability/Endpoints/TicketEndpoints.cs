using Microsoft.AspNetCore.Mvc;
using Scalability.Services;

namespace Scalability.Endpoints;

public static class TicketEndpoints
{
    public static void ConfigureTicketEndpoints(this WebApplication app)
    {
        app.MapPost("/api/ticket-number", GenerateTicketNumber);
        app.MapGet("api/ticket-numbers", FetchAllTicketNumbers);
    }

    public static async Task<IResult> GenerateTicketNumber(
        [FromServices] ITicketService ticketService,
        CancellationToken cancellationToken = default)
    {
        var ticketNumber = await ticketService.GenerateTicketNumber(cancellationToken);
        return Results.Ok(ticketNumber);
    }

    public static async Task<IResult> FetchAllTicketNumbers(
        [FromServices] ITicketService ticketService,
        CancellationToken cancellationToken = default)
    {
        var ticketNumbers = await ticketService.FetchAllTicketNumbers(cancellationToken);
        return Results.Ok(ticketNumbers);
    }
}
