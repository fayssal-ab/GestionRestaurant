using System.ComponentModel.DataAnnotations;

namespace GestionRestaurant.Models
{
    // Une vente est enregistrée quand le client paie une commande servie.
    public class Vente
    {
        [Key]
        public int IdVente { get; set; }

        [Display(Name = "Date de la vente")]
        public DateTime DateVente { get; set; } = DateTime.Now;

        // Total de la commande, avant la remise
        [Display(Name = "Montant total")]
        public double MontantTotal { get; set; }

        // Une commande donne au maximum une vente
        public int CommandeId { get; set; }
        public Commande? Commande { get; set; }

        public Facture? Facture { get; set; }
    }
}
