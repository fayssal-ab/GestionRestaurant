using System.ComponentModel.DataAnnotations;

namespace GestionRestaurant.Models
{
    // Modèle conforme au diagramme de classes (Partie 3 : Menu),
    // ajouté de façon minimale pour que la partie Commandes compile et fonctionne de bout en bout.
    public class Plat
    {
        [Key]
        public int IdPlat { get; set; }

        [Required(ErrorMessage = "Le nom du plat est obligatoire")]
        [StringLength(100)]
        public string Nom { get; set; } = "";

        [StringLength(500)]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Le prix est obligatoire")]
        [Range(0.01, 100000, ErrorMessage = "Le prix doit être strictement positif")]
        public double Prix { get; set; }

        [Display(Name = "Disponible")]
        public bool Disponibilite { get; set; } = true;
    }
}
