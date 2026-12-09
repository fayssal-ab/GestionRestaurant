using GestionRestaurant.Web.Models.Commandes;

namespace GestionRestaurant.Web.Models.Ventes;

// Personne 5 — Ventes et planning
public class Vente
{
    public int IdVente { get; set; }
    public DateTime DateVente { get; set; } = DateTime.Now;
    public double MontantTotal { get; set; }

    public int CommandeId { get; set; }
    public Commande? Commande { get; set; }

    public Facture? Facture { get; set; }
}
