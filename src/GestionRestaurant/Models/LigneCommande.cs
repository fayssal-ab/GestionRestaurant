using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionRestaurant.Models
{
    public class LigneCommande
    {
        [Key]
        public int IdLigneCommande { get; set; }

        [Required]
        [Range(1, 100, ErrorMessage = "La quantité doit être comprise entre 1 et 100")]
        [Display(Name = "Quantité")]
        public int Quantite { get; set; } = 1;

        [Display(Name = "Prix unitaire")]
        public double PrixUnitaire { get; set; }

        [Display(Name = "Sous-total")]
        public double SousTotal { get; set; }

        [StringLength(250, ErrorMessage = "La personnalisation ne doit pas dépasser 250 caractères")]
        [Display(Name = "Personnalisation")]
        public string? Personnalisation { get; set; }

        [ForeignKey("Commande")]
        public int CommandeId { get; set; }
        public Commande? Commande { get; set; }

        [ForeignKey("Plat")]
        [Display(Name = "Plat")]
        public int PlatId { get; set; }
        public Plat? Plat { get; set; }
    }
}
