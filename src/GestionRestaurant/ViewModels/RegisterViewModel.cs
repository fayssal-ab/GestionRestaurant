using System.ComponentModel.DataAnnotations;

namespace GestionRestaurant.ViewModels
{
    // Formulaire d'inscription d'un client
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "Le nom est obligatoire")]
        [StringLength(50)]
        public string Nom { get; set; } = "";

        [Required(ErrorMessage = "Le prénom est obligatoire")]
        [StringLength(50)]
        [Display(Name = "Prénom")]
        public string Prenom { get; set; } = "";

        [Required(ErrorMessage = "L'email est obligatoire")]
        [EmailAddress(ErrorMessage = "Email invalide")]
        public string Email { get; set; } = "";

        [Phone(ErrorMessage = "Téléphone invalide")]
        [Display(Name = "Téléphone")]
        public string? Telephone { get; set; }

        [StringLength(200)]
        public string? Adresse { get; set; }

        [Required(ErrorMessage = "Le mot de passe est obligatoire")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Au moins 6 caractères")]
        [DataType(DataType.Password)]
        [Display(Name = "Mot de passe")]
        public string MotDePasse { get; set; } = "";

        [Required(ErrorMessage = "Confirmez le mot de passe")]
        [Compare("MotDePasse", ErrorMessage = "Les deux mots de passe sont différents")]
        [DataType(DataType.Password)]
        [Display(Name = "Confirmer le mot de passe")]
        public string ConfirmerMotDePasse { get; set; } = "";
    }
}
