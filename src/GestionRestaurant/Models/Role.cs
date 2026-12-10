using System.ComponentModel.DataAnnotations;

namespace GestionRestaurant.Models
{
    // Le poste de l'employé : Chef de salle, Caissier, Serveur...
    public class Role
    {
        [Key]
        public int IdRole { get; set; }

        [Required(ErrorMessage = "Le nom du rôle est obligatoire")]
        [StringLength(50)]
        public string Nom { get; set; } = "";

        [StringLength(250)]
        public string? Description { get; set; }

        public List<Employe> Employes { get; set; } = new();
    }
}
