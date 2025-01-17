using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Scability.Models;

[PrimaryKey(nameof(Id))]
public class Ticket
{
    [Key]
    public int Id { get; set; }
    public int Number { get; set; }

    public Ticket GetNextTicket()
    {
        return new Ticket
        {
            Number = this.Number + 1
        };
    }
}