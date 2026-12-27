namespace GestionRestaurant.Models
{
    public class Serveur : Employe
    {
        public List<Commande> Commandes { get; set; } = new();
    }
}
