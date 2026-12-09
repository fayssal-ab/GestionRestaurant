using GestionRestaurant.Web.Models.Auth;

namespace GestionRestaurant.Web.Models.Ventes;

public class Tache
{
    public int IdTache { get; set; }
    public string Description { get; set; } = string.Empty;
    public DateTime DateDebut { get; set; }
    public DateTime DateFin { get; set; }
    public string Statut { get; set; } = string.Empty;

    public int EmployeId { get; set; }
    public Employe? Employe { get; set; }
}
