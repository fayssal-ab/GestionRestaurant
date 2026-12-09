using GestionRestaurant.Web.Models.Auth;

namespace GestionRestaurant.Web.Models.Ventes;

public class Horaire
{
    public int IdHoraire { get; set; }
    public string Jour { get; set; } = string.Empty;
    public TimeSpan HeureDebut { get; set; }
    public TimeSpan HeureFin { get; set; }

    public int EmployeId { get; set; }
    public Employe? Employe { get; set; }
}
