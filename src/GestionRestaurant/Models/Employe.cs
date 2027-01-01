using System.ComponentModel.DataAnnotations;

namespace GestionRestaurant.Models
{
    // Classe mère des employés (Serveur et Gerant).
    public abstract class Employe : Utilisateur
    {
        [DataType(DataType.Date)]
        [Display(Name = "Date d'embauche")]
        public DateTime DateEmbauche { get; set; }

        [Range(0, 1000000, ErrorMessage = "Le salaire doit être positif")]
        public double Salaire { get; set; }

        // Chaque employé possède un seul rôle (poste occupé)
        [Display(Name = "Rôle")]
        public int RoleId { get; set; }
        public Role? Role { get; set; }

        public List<Horaire> Horaires { get; set; } = new();
        public List<Tache> Taches { get; set; } = new();
    }
}
