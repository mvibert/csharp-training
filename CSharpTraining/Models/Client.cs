namespace Models;

// Equivalent of a JPA entity (@Entity). No annotation needed here :
// EF Core recognizes "Id" as the primary key by convention (like @Id + @GeneratedValue(IDENTITY)).
public class Client
{
    public int Id { get; set; }

    public required string Nom { get; set; }

    public required bool Actif { get; set; }

    public List<Commande> Commandes { get; set; } = new();

}
