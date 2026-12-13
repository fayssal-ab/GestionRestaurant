
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionRestaurant.Models
{
    public class Reservation
    {
        [Key]
        public int IdReservation { get; set; }

        [Required(ErrorMessage = "La date de réservation est obligatoire")]
        [Display(Name = "Date")]
        public DateTime DateHeure { get; set; }

        [Required(ErrorMessage = "L'heure de début est obligatoire")]
        [Display(Name = "Heure de début")]
        public TimeSpan HeureDebut { get; set; }

        [Required(ErrorMessage = "L'heure de fin est obligatoire")]
        [Display(Name = "Heure de fin")]
        public TimeSpan HeureFin { get; set; }

        [Required(ErrorMessage = "Le nombre de personnes est obligatoire")]
        [Range(1, 50, ErrorMessage = "Le nombre de personnes doit être entre 1 et 50")]
        [Display(Name = "Nombre de personnes")]
        public int NombrePersonnes { get; set; }

        public StatutReservation Statut { get; set; }
            = StatutReservation.EnAttente;

        [ForeignKey("Client")]
        public int ClientId { get; set; }

        public Client? Client { get; set; }

        [ForeignKey("TableRestaurant")]
        public int TableRestaurantId { get; set; }

        public TableRestaurant? TableRestaurant { get; set; }
    }
}
