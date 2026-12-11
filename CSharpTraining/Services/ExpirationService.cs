namespace Services;

public class ExpirationService
{
    private readonly TimeProvider _provider;

    public ExpirationService(TimeProvider provider) => _provider = provider;

    public bool EstExpiree(DateTimeOffset creation)  => _provider.GetUtcNow() > creation.AddMinutes(30);

}
