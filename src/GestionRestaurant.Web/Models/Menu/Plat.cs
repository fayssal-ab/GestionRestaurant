using GestionRestaurant.Web.Models.Commandes;

namespace GestionRestaurant.Web.Models.Menu;

// Personne 3 — Menu et stock
public class Plat
{
    public int IdPlat { get; set; }
    public string Nom { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public double Prix { get; set; }
    public bool Disponibilite { get; set; } = true;

    public ICollection<Composition> Compositions { get; set; } = new List<Composition>();
    public ICollection<LigneCommande> LignesCommande { get; set; } = new List<LigneCommande>();
}
