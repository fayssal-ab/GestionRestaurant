using System.ComponentModel.DataAnnotations;

namespace GestionRestaurant.ViewModels
{
    public class RenvoyerActivationViewModel
    {
        [Required(ErrorMessage = "L'email est obligatoire")]
        [EmailAddress(ErrorMessage = "Email invalide")]
        public string Email { get; set; } = "";
    }
}
