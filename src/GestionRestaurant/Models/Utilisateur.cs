using System.ComponentModel.DataAnnotations;

namespace GestionRestaurant.Models
{
    // Classe mère de tous les utilisateurs : Client, Serveur et Gerant.
    // Elle est abstraite : on ne crée jamais un "Utilisateur" tout seul.
    public abstract class Utilisateur
    {
        [Key]
        public int IdUtilisateur { get; set; }

        [Required(ErrorMessage = "Le nom est obligatoire")]
        [StringLength(50)]
        public string Nom { get; set; } = "";

        [Required(ErrorMessage = "Le prénom est obligatoire")]
        [StringLength(50)]
        [Display(Name = "Prénom")]
        public string Prenom { get; set; } = "";

        [Required(ErrorMessage = "L'email est obligatoire")]
        [EmailAddress(ErrorMessage = "Email invalide")]
        [StringLength(100)]
        public string Email { get; set; } = "";

        [Phone(ErrorMessage = "Téléphone invalide")]
        [StringLength(20)]
        [Display(Name = "Téléphone")]
        public string? Telephone { get; set; }

        // On ne garde jamais le mot de passe en clair : seulement son hash.
        public string MotDePasse { get; set; } = "";

        public string NomComplet => Prenom + " " + Nom;
    }
}
