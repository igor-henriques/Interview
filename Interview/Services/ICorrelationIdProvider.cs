
namespace Interview.Services
{
    public interface ICorrelationIdProvider
    {
        Guid GetCorrelationId();
    }
}