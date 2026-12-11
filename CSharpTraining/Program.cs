using Data;
using Services;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.AspNetCore.Http;
using Dtos;
using Models;
using Microsoft.AspNetCore.Http.HttpResults;

var builder = WebApplication.CreateBuilder(args);

// --- Saves services in the container DI ---
// It's the equivalent of Spring's component scanning (@Component/@Service/@Repository)
// but explicit: each service is declared here with its lifetime.

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(); // generates JSON OpenAPI consumed by the Swagger UI

// AddDbContext = "Scoped" by default : one instance of DbContext by HTTP request,
// like a Hibernate Session linked to the request.
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Store")
        ?? "Data Source=store.db"));

// Scoped : one instance per request (the default in Spring for a @Service bean).
builder.Services.AddScoped<IClientService, ClientService>();

var app = builder.Build();

// Applies migrations of EF Core at startup (equivalent of Flyway/Liquibase
// launched automatically, or spring.jpa.hibernate.ddl-auto=update with more control).
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(); // available on /swagger, like /swagger-ui.html with springdoc
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.MapGet("/clients/{id:int}",
    async Task<Results<Ok<ClientDto>, NotFound>> (int id, AppDbContext db, CancellationToken ct) =>
{
    var dto = await db.Clients
        .Where(c => c.Id == id)
        .Select(c => new ClientDto(c.Id, c.Nom, c.Commandes.Count))
        .FirstOrDefaultAsync(ct);

    if (dto is null) return TypedResults.NotFound();
    return TypedResults.Ok(dto);
});

app.MapPost("/clients",
    async Task<Results<Created<ClientDto>, ValidationProblem>> (CreerClientRequest req, AppDbContext db, CancellationToken ct) =>
{
    if (string.IsNullOrWhiteSpace(req.Nom))
        return TypedResults.ValidationProblem(new Dictionary<string, string[]>
        {
            ["Nom"] = ["Le nom est obligatoire."]
        });

    var client = new Client { Nom = req.Nom, Actif = true };
    db.Clients.Add(client);
    await db.SaveChangesAsync(ct);

    return TypedResults.Created($"/clients/{client.Id}", new ClientDto(client.Id, client.Nom, 0));
});

app.Run();
