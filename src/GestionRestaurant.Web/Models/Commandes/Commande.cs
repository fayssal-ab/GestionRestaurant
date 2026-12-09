using GestionRestaurant.Web.Models.Auth;
using GestionRestaurant.Web.Models.Reservations;
using GestionRestaurant.Web.Models.Ventes;

namespace GestionRestaurant.Web.Models.Commandes;

public class Commande
{
    public int IdCommande { get; set; }
    public DateTime DateCommande { get; set; } = DateTime.Now;
    public string Statut { get; set; } = string.Empty;
    public double Total { get; set; }
    public ModeCommande ModeCommande { get; set; }

    public int ClientId { get; set; }
    public Client? Client { get; set; }

    public int? ServeurId { get; set; }
    public Serveur? Serveur { get; set; }

    public int? TableRestaurantId { get; set; } // null si à emporter
    public TableRestaurant? Table { get; set; }

    public ICollection<LigneCommande> Lignes { get; set; } = new List<LigneCommande>();
    public Vente? Vente { get; set; }
}
