using GestionRestaurant.Web.Models.Ventes;

namespace GestionRestaurant.Web.Models.Auth;

public abstract class Employe : Utilisateur
{
    public DateTime DateEmbauche { get; set; }
    public double Salaire { get; set; }

    public int RoleId { get; set; }
    public Role? Role { get; set; }

    public ICollection<Tache> Taches { get; set; } = new List<Tache>();
    public ICollection<Horaire> Horaires { get; set; } = new List<Horaire>();
}
