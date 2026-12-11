using Dtos;

namespace Services;

// The interface = the contract, injected into the controller (like a @Service interface).
// We'll come back to this: it's what allows us to easily mock in unit tests.
public interface IClientService
{
    Task<ClientDto> GetByIdAsync(int id, CancellationToken ct);
}
