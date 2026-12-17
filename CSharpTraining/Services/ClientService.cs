using Data;
using Dtos;
using Models;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Services;

// [Scoped] in Program.cs : one instance by HTTP request, like the "request" scope
// implicit in a Spring @Service that depends on an EntityManager/Session.
public class ClientService(AppDbContext db, ILogger logger) : IClientService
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

    public async Task<IResult> CreateAsync(ClientDto dto, CancellationToken ct)
    {
        var client = new Client(dto.Nom, actif: true);
        db.Clients.Add(client);

        try
        {
            await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex)
        {
            logger.LogError(ex, "Échec de l'enregistrement d'un client");
            return TypedResults.Conflict("Le client n'a pas pu être enregistré.");
        }

        return TypedResults.Created($"/clients/{client.Id}", new ClientDto(client.Id, client.Nom, 0));
    }

}
