using GestionRestaurant.Web.Models.Commandes;
using GestionRestaurant.Web.Models.Reservations;

namespace GestionRestaurant.Web.Models.Auth;

public class Client : Utilisateur
{
    public string Adresse { get; set; } = string.Empty;

    public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
    public ICollection<Commande> Commandes { get; set; } = new List<Commande>();
}
