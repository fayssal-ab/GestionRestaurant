using System.ComponentModel.DataAnnotations;

namespace GestionRestaurant.Models
{
    // Un créneau de travail qui revient chaque semaine
    public class Horaire : IValidatableObject
    {
        [Key]
        public int IdHoraire { get; set; }

        [EnumDataType(typeof(JourSemaine), ErrorMessage = "Choisissez un jour")]
        public JourSemaine Jour { get; set; } = JourSemaine.Lundi;

        [DataType(DataType.Time)]
        [Display(Name = "Heure de début")]
        public TimeSpan HeureDebut { get; set; }

        [DataType(DataType.Time)]
        [Display(Name = "Heure de fin")]
        public TimeSpan HeureFin { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Choisissez un employé")]
        [Display(Name = "Employé")]
        public int EmployeId { get; set; }
        public Employe? Employe { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext context)
        {
            if (HeureFin <= HeureDebut)
            {
                yield return new ValidationResult("L'heure de fin doit être après l'heure de début", new[] { nameof(HeureFin) });
            }
        }
    }
}
