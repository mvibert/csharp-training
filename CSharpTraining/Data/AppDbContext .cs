using Models;
using Microsoft.EntityFrameworkCore;

namespace Data;

// Equivalent of a pair EntityManager + Hibernate Session. None  custom Repository is written : DbSet<Client> and DbSet<Commande> are used
// directly with LINQ (like a JpaRepository<Book, Integer> but without the automatic derived methods).
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Client> Clients => Set<Client>();
    public DbSet<Commande> Commandes => Set<Commande>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Fluent API : the equivalent of @Table / @Column / constraints in XML/annotations JPA.
        modelBuilder.Entity<Client>(entity =>
        {
            entity.Property(c => c.Nom).HasMaxLength(150);
            entity.Property(c => c.Actif).HasDefaultValue(true);
        });

        modelBuilder.Entity<Commande>(entity =>
        {
            entity.Property(c => c.Creation).HasDefaultValueSql("datetime('now')");
        });
    }
}
