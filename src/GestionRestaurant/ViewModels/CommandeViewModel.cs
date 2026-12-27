using System.ComponentModel.DataAnnotations;
using GestionRestaurant.Models;

namespace GestionRestaurant.ViewModels
{
    public class LigneCommandeFormViewModel
    {
        [Required(ErrorMessage = "Veuillez choisir un plat")]
        [Display(Name = "Plat")]
        public int PlatId { get; set; }

        [Required(ErrorMessage = "La quantité est obligatoire")]
        [Range(1, 100, ErrorMessage = "La quantité doit être comprise entre 1 et 100")]
        [Display(Name = "Quantité")]
        public int Quantite { get; set; } = 1;

        [StringLength(250, ErrorMessage = "La personnalisation ne doit pas dépasser 250 caractères")]
        [Display(Name = "Personnalisation")]
        public string? Personnalisation { get; set; }
    }

    public class CommandeFormViewModel
    {
        public int? IdCommande { get; set; }

        [Required(ErrorMessage = "Le mode de commande est obligatoire")]
        [Display(Name = "Mode de commande")]
        public ModeCommande ModeCommande { get; set; } = ModeCommande.SUR_PLACE;

        [Display(Name = "Client")]
        public int? ClientId { get; set; }

        [Display(Name = "Table")]
        public int? TableRestaurantId { get; set; }

        [Display(Name = "Statut")]
        public StatutCommande Statut { get; set; } = StatutCommande.EnAttente;

        public List<LigneCommandeFormViewModel> Lignes { get; set; } = new()
        {
            new LigneCommandeFormViewModel()
        };
    }
}
