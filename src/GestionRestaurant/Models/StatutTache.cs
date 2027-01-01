using System.ComponentModel.DataAnnotations;

namespace GestionRestaurant.Models
{
    public enum StatutTache
    {
        [Display(Name = "À faire")]
        AFaire,

        [Display(Name = "En cours")]
        EnCours,

        [Display(Name = "Terminée")]
        Terminee
    }
}
