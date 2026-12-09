using GestionRestaurant.Web.Models.Commandes;
using GestionRestaurant.Web.Models.Menu;

namespace GestionRestaurant.Tests;

public class ModelSmokeTests
{
    [Fact]
    public void Le_modele_EF_se_construit()
    {
        using var db = TestDbFactory.Create();
        Assert.NotNull(db.Model.FindEntityType(typeof(Commande)));
    }

    [Fact]
    public void On_peut_enregistrer_un_plat()
    {
        using var db = TestDbFactory.Create();
        db.Plats.Add(new Plat { Nom = "Tajine", Prix = 60 });
        db.SaveChanges();
        Assert.Equal(1, db.Plats.Count());
    }
}
