using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionRestaurant.Models
{
    public class Commande
    {
        [Key]
        public int IdCommande { get; set; }

        [Display(Name = "Date de commande")]
        public DateTime DateCommande { get; set; } = DateTime.Now;

        [Display(Name = "Statut")]
        public StatutCommande Statut { get; set; } = StatutCommande.EnAttente;

        [Range(0, 1000000)]
        public double Total { get; set; }

        [Required(ErrorMessage = "Le mode de commande est obligatoire")]
        [Display(Name = "Mode de commande")]
        public ModeCommande ModeCommande { get; set; } = ModeCommande.SUR_PLACE;

        [ForeignKey("Client")]
        [Display(Name = "Client")]
        public int ClientId { get; set; }
        public Client? Client { get; set; }

        [ForeignKey("Serveur")]
        [Display(Name = "Serveur")]
        public int? ServeurId { get; set; }
        public Serveur? Serveur { get; set; }

        [ForeignKey("TableRestaurant")]
        [Display(Name = "Table")]
        public int? TableRestaurantId { get; set; }
        public TableRestaurant? TableRestaurant { get; set; }

        public List<LigneCommande> Lignes { get; set; } = new();

        // Remplie quand la commande est payée (Partie 5)
        public Vente? Vente { get; set; }
    }
}
