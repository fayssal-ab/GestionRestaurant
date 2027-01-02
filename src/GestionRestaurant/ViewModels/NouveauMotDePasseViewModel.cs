using System.ComponentModel.DataAnnotations;

namespace GestionRestaurant.ViewModels
{
    // Formulaire ouvert par le lien « mot de passe oublié »
    public class NouveauMotDePasseViewModel
    {
        [Required]
        public string Jeton { get; set; } = "";

        [Required(ErrorMessage = "Le mot de passe est obligatoire")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Au moins 6 caractères")]
        [DataType(DataType.Password)]
        [Display(Name = "Nouveau mot de passe")]
        public string MotDePasse { get; set; } = "";

        [Required(ErrorMessage = "Confirmez le mot de passe")]
        [Compare("MotDePasse", ErrorMessage = "Les deux mots de passe sont différents")]
        [DataType(DataType.Password)]
        [Display(Name = "Confirmer le mot de passe")]
        public string ConfirmerMotDePasse { get; set; } = "";
    }
}
