using System.ComponentModel.DataAnnotations;

namespace GestionRestaurant.ViewModels
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "L'email est obligatoire")]
        [EmailAddress(ErrorMessage = "Email invalide")]
        public string Email { get; set; } = "";

        [Required(ErrorMessage = "Le mot de passe est obligatoire")]
        [DataType(DataType.Password)]
        [Display(Name = "Mot de passe")]
        public string MotDePasse { get; set; } = "";

        // La page demandée avant d'être envoyé vers la connexion
        public string? ReturnUrl { get; set; }
    }
}
