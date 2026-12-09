using GestionRestaurant.Web.Models.Commandes;

namespace GestionRestaurant.Web.Models.Reservations;

public class TableRestaurant
{
    public int IdTable { get; set; }
    public int Numero { get; set; }
    public int Capacite { get; set; }
    public string Statut { get; set; } = string.Empty;

    public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
    public ICollection<Commande> Commandes { get; set; } = new List<Commande>();
}
