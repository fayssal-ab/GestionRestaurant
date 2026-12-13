
using System.ComponentModel.DataAnnotations;

namespace GestionRestaurant.Models
{
    public class TableRestaurant
    {
        [Key]
        public int IdTable { get; set; }

        [Required(ErrorMessage = "Le numéro de table est obligatoire")]
        [Range(1, 1000)]
        [Display(Name = "Numéro de table")]
        public int NumeroTable { get; set; }

        [Required(ErrorMessage = "La capacité est obligatoire")]
        [Range(1, 50, ErrorMessage = "La capacité doit être comprise entre 1 et 50")]
        public int Capacite { get; set; }

        public bool EstActive { get; set; } = true;

        public List<Reservation> Reservations { get; set; } = new();
    }
}
