namespace GestionRestaurant.Web.Models.Menu;

public class Ingredient
{
    public int IdIngredient { get; set; }
    public string Nom { get; set; } = string.Empty;
    public string Unite { get; set; } = string.Empty;
    public double QuantiteStock { get; set; }
    public double SeuilMinimum { get; set; }

    public ICollection<Composition> Compositions { get; set; } = new List<Composition>();
}
