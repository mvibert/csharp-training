namespace Models;

// Equivalent of a JPA entity (@Entity). No annotation needed here :
// EF Core recognizes "Id" as the primary key by convention (like @Id + @GeneratedValue(IDENTITY)).
public class Commande
{
    public int Id { get; set; }

    public required int ClientId { get; set; }

    public required DateTimeOffset Creation { get; set; }
}
