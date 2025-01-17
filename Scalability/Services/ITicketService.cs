
namespace Scalability.Services
{
    public interface ITicketService
    {
        Task<IEnumerable<int>> FetchAllTicketNumbers(CancellationToken cancellationToken = default);
        Task<int> GenerateTicketNumber(CancellationToken cancellationToken = default);
    }
}