using System.ComponentModel.DataAnnotations;

namespace GestionRestaurant.Models
{
    public class Client : Utilisateur
    {
        [StringLength(200)]
        public string? Adresse { get; set; }
    }
}
