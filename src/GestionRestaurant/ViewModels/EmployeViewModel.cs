using System.ComponentModel.DataAnnotations;

namespace GestionRestaurant.ViewModels
{
    // Formulaire d'ajout et de modification d'un employé.
    // On passe par ce formulaire pour pouvoir choisir le type (Serveur ou Gerant)
    // et pour ne pas afficher le hash du mot de passe.
    public class EmployeViewModel
    {
        public int IdUtilisateur { get; set; }

        [Required(ErrorMessage = "Choisissez le type d'employé")]
        [Display(Name = "Type d'employé")]
        public string Type { get; set; } = "Serveur";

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

        [Required(ErrorMessage = "La date d'embauche est obligatoire")]
        [DataType(DataType.Date)]
        [Display(Name = "Date d'embauche")]
        public DateTime DateEmbauche { get; set; } = DateTime.Today;

        [Range(0, 1000000, ErrorMessage = "Le salaire doit être positif")]
        public double Salaire { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Choisissez un rôle")]
        [Display(Name = "Rôle")]
        public int RoleId { get; set; }

        // Obligatoire à l'ajout. A la modification, vide = on garde l'ancien.
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Au moins 6 caractères")]
        [DataType(DataType.Password)]
        [Display(Name = "Mot de passe")]
        public string? MotDePasse { get; set; }
    }
}
