namespace GestionRestaurant.Web.Models.Auth;

public class Role
{
    public int IdRole { get; set; }
    public string Nom { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    public ICollection<Employe> Employes { get; set; } = new List<Employe>();
}
