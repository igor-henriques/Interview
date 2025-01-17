namespace Interview.Services;

public sealed class CorrelationIdProvider : ICorrelationIdProvider
{
    private Guid? _correlationId;

    public Guid GetCorrelationId()
    {
        if (_correlationId is not null)
        {
            return _correlationId.Value;
        }

        _correlationId = Guid.NewGuid();

        return _correlationId.Value;
    }
}
