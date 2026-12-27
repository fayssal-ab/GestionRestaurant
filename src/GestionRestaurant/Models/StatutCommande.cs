using System.ComponentModel.DataAnnotations;

namespace GestionRestaurant.Models
{
    public enum StatutCommande
    {
        [Display(Name = "En attente")]
        EnAttente,

        [Display(Name = "Validée")]
        Validee,

        [Display(Name = "En préparation")]
        EnPreparation,

        [Display(Name = "Prête")]
        Prete,

        [Display(Name = "Servie")]
        Servie,

        [Display(Name = "Annulée")]
        Annulee
    }
}
