using GestionRestaurant.Web.Models.Commandes;

namespace GestionRestaurant.Web.Models.Auth;

public class Serveur : Employe
{
    public ICollection<Commande> Commandes { get; set; } = new List<Commande>();
}
