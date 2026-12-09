namespace GestionRestaurant.Web.Models.Ventes;

public class Facture
{
    public int IdFacture { get; set; }
    public DateTime DateFacture { get; set; } = DateTime.Now;
    public double MontantHT { get; set; }
    public double Remise { get; set; }
    public double MontantTTC { get; set; }

    public int VenteId { get; set; }
    public Vente? Vente { get; set; }
}
