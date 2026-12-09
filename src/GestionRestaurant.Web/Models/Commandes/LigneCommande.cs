using GestionRestaurant.Web.Models.Menu;

namespace GestionRestaurant.Web.Models.Commandes;

public class LigneCommande
{
    public int IdLigneCommande { get; set; }
    public int Quantite { get; set; }
    public double PrixUnitaire { get; set; }
    public double SousTotal { get; set; }
    public string Personnalisation { get; set; } = string.Empty;

    public int CommandeId { get; set; }
    public Commande? Commande { get; set; }

    public int PlatId { get; set; }
    public Plat? Plat { get; set; }
}
