using Data;
using Dtos;
using Microsoft.EntityFrameworkCore;

namespace Services;

// [Scoped] in Program.cs : one instance by HTTP request, like the "request" scope
// implicit in a Spring @Service that depends on an EntityManager/Session.
public class ClientService(AppDbContext db) : IClientService
{
    public async Task<ClientDto> GetByIdAsync(int id, CancellationToken ct)
    {
        // IQueryable : nothing is executed in database before the final ToListAsync.
        // It's the equivalent of a Specification/Criteria API built dynamically.
        var client = await db.Clients
            .Where(c => c.Id == id)
            .Select(c => new ClientDto(c.Id, c.Nom, c.Commandes.Count))
            .FirstOrDefaultAsync(ct);
        return client is null ? throw new KeyNotFoundException($"Client {id} not found") : client;
    }

}
