using System.ComponentModel.DataAnnotations;

namespace GestionRestaurant.Models
{
    public class Facture
    {
        [Key]
        public int IdFacture { get; set; }

        [Display(Name = "Date de la facture")]
        public DateTime DateFacture { get; set; } = DateTime.Now;

        [Display(Name = "Montant HT")]
        public double MontantHT { get; set; }

        // Remise en pourcentage (10 = 10 %)
        [Range(0, 100, ErrorMessage = "La remise doit être entre 0 et 100 %")]
        [Display(Name = "Remise (%)")]
        public double Remise { get; set; }

        // Montant payé par le client, remise déduite
        [Display(Name = "Montant TTC")]
        public double MontantTTC { get; set; }

        public int VenteId { get; set; }
        public Vente? Vente { get; set; }
    }
}
