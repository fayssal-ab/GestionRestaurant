using System.ComponentModel.DataAnnotations;

namespace GestionRestaurant.Models
{
    public class Tache : IValidatableObject
    {
        [Key]
        public int IdTache { get; set; }

        [Required(ErrorMessage = "La description est obligatoire")]
        [StringLength(250)]
        public string Description { get; set; } = "";

        [DataType(DataType.Date)]
        [Display(Name = "Date de début")]
        public DateTime DateDebut { get; set; } = DateTime.Today;

        [DataType(DataType.Date)]
        [Display(Name = "Date de fin")]
        public DateTime DateFin { get; set; } = DateTime.Today;

        [EnumDataType(typeof(StatutTache), ErrorMessage = "Statut invalide")]
        public StatutTache Statut { get; set; } = StatutTache.AFaire;

        [Range(1, int.MaxValue, ErrorMessage = "Choisissez un employé")]
        [Display(Name = "Employé")]
        public int EmployeId { get; set; }
        public Employe? Employe { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext context)
        {
            if (DateFin < DateDebut)
            {
                yield return new ValidationResult("La date de fin doit être après la date de début", new[] { nameof(DateFin) });
            }
        }
    }
}
