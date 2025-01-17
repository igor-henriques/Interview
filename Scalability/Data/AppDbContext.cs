using Microsoft.EntityFrameworkCore;
using Scability.Models;

namespace Scability.Data;

public sealed class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Ticket> Tickets { get; init; }
}