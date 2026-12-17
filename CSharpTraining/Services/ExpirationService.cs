namespace Services;

public class ExpirationService
{
    private readonly TimeProvider _provider;

    public static int DureeExpirationMinutes => 30;

    public ExpirationService(TimeProvider provider) => _provider = provider;

    public bool EstExpiree(DateTimeOffset creation)
    {
        return _provider.GetUtcNow() > creation.AddMinutes(DureeExpirationMinutes);
    }

    public int GetDureeRestantePourUniteFournie(DateTimeOffset creation, int minutesConversion)
    {
        try
        {
            var expirationTime = creation.AddMinutes(DureeExpirationMinutes);
            var remainingTime = expirationTime - _provider.GetUtcNow();
            return (int)remainingTime.TotalMinutes / minutesConversion;
        }
        catch (DivideByZeroException ex)
        {
            Console.WriteLine($"DivideByZeroException: {ex.Message}");
            Console.WriteLine($"DivideByZeroException: {ex.StackTrace}");
            throw;
        }
    }

}
