using System.Diagnostics.CodeAnalysis;

namespace Models;

// Equivalent of a JPA entity (@Entity). No annotation needed here :
// EF Core recognizes "Id" as the primary key by convention (like @Id + @GeneratedValue(IDENTITY)).
public class Client
{
    // [SetsRequiredMembers] tells the compiler this constructor sets the "required" properties,
    // otherwise "new Client(...)" would still have to set them in an initializer { ... } (CS9035).
    [SetsRequiredMembers]
    public Client(string nom, bool actif)
    {
        Nom = nom;
        Actif = actif;
    }

    public int Id { get; set; }

    public required string Nom { get; set; }

    public required bool Actif { get; set; }

    public List<Commande> Commandes { get; set; } = new();

}
