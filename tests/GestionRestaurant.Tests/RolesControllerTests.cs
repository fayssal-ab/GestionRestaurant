using GestionRestaurant.Controllers;
using GestionRestaurant.Models;
using Microsoft.AspNetCore.Mvc;

namespace GestionRestaurant.Tests
{
    public class RolesControllerTests
    {
        [Fact]
        public void Un_role_utilise_par_un_employe_n_est_pas_supprime()
        {
            using var db = TestDb.Creer();
            var role = new Role { Nom = "Caissier" };
            db.Roles.Add(role);
            db.Serveurs.Add(new Serveur { Nom = "Bennani", Prenom = "Omar", Email = "omar@mail.com", Role = role });
            db.SaveChanges();

            var controller = new RolesController(db);
            var resultat = controller.DeleteConfirmed(role.IdRole);

            Assert.IsType<ViewResult>(resultat);
            Assert.False(controller.ModelState.IsValid);
            Assert.Equal(1, db.Roles.Count());
        }

        [Fact]
        public void Un_role_sans_employe_est_supprime()
        {
            using var db = TestDb.Creer();
            var role = new Role { Nom = "Plongeur" };
            db.Roles.Add(role);
            db.SaveChanges();

            var controller = new RolesController(db);
            var resultat = controller.DeleteConfirmed(role.IdRole);

            Assert.IsType<RedirectToActionResult>(resultat);
            Assert.Equal(0, db.Roles.Count());
        }

        [Fact]
        public void On_ne_peut_pas_creer_deux_roles_avec_le_meme_nom()
        {
            using var db = TestDb.Creer();
            db.Roles.Add(new Role { Nom = "Serveur" });
            db.SaveChanges();

            var controller = new RolesController(db);
            var resultat = controller.Create(new Role { Nom = "Serveur" });

            Assert.IsType<ViewResult>(resultat);
            Assert.Equal(1, db.Roles.Count());
        }
    }
}
