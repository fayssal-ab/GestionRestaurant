namespace GestionRestaurant.Web.Models.Menu;

// Classe d'association Plat <-> Ingredient
public class Composition
{
    public int PlatId { get; set; }
    public Plat? Plat { get; set; }

    public int IngredientId { get; set; }
    public Ingredient? Ingredient { get; set; }

    public double QuantiteNecessaire { get; set; }
}
