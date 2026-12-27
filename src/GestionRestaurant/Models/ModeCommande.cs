using System.ComponentModel.DataAnnotations;

namespace GestionRestaurant.Models
{
    public enum ModeCommande
    {
        [Display(Name = "Sur place")]
        SUR_PLACE,

        [Display(Name = "À emporter")]
        A_EMPORTER
    }
}
