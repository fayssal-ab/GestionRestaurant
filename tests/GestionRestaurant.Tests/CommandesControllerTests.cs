using System.Security.Claims;
using GestionRestaurant.Controllers;
using GestionRestaurant.Data;
using GestionRestaurant.Models;
using GestionRestaurant.Services;
using GestionRestaurant.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace GestionRestaurant.Tests
{
    public class CommandesControllerTests
    {
        private static CommandesController CreerController(RestaurantContext db, int userId, string role)
        {
            var service = new CommandeService(db);
            var controller = new CommandesController(db, service);

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
                new Claim(ClaimTypes.Role, role)
            };
            var httpContext = new DefaultHttpContext
            {
                User = new ClaimsPrincipal(new ClaimsIdentity(claims, "Test"))
            };

            controller.ControllerContext = new ControllerContext { HttpContext = httpContext };
            controller.TempData = new TempDataDictionary(httpContext, new FakeTempDataProvider());
            return controller;
        }

        private sealed class FakeTempDataProvider : ITempDataProvider
        {
            public IDictionary<string, object> LoadTempData(HttpContext context) => new Dictionary<string, object>();
            public void SaveTempData(HttpContext context, IDictionary<string, object> values) { }
        }

        [Fact]
        public async Task Client_cree_commande_est_redirige_vers_MesCommandes_et_associe_a_son_id()
        {
            using var db = TestDb.Creer();
            var client = new Client { Nom = "Alami", Prenom = "Sara", Email = "sara@mail.com" };
            var plat = new Plat { Nom = "Couscous", Prix = 110, Disponibilite = true };
            db.Clients.Add(client);
            db.Plats.Add(plat);
            db.SaveChanges();

            var controller = CreerController(db, client.IdUtilisateur, "Client");
            var model = new CommandeFormViewModel
            {
                ModeCommande = ModeCommande.A_EMPORTER,
                Lignes = new List<LigneCommandeFormViewModel>
                {
                    new() { PlatId = plat.IdPlat, Quantite = 2, Personnalisation = "Sans pois chiches" }
                }
            };

            var resultat = await controller.Create(model);

            var redirect = Assert.IsType<RedirectToActionResult>(resultat);
            Assert.Equal("MesCommandes", redirect.ActionName);
            var commande = Assert.Single(db.Commandes);
            Assert.Equal(client.IdUtilisateur, commande.ClientId);
            Assert.Equal(220, commande.Total);
        }

        [Fact]
        public async Task Serveur_cree_commande_enregistre_ServeurId_et_redirige_vers_Index()
        {
            using var db = TestDb.Creer();
            var role = new Role { Nom = "Serveur" };
            db.Roles.Add(role);
            var client = new Client { Nom = "Alami", Prenom = "Sara", Email = "sara@mail.com" };
            var serveur = new Serveur { Nom = "Bennani", Prenom = "Omar", Email = "omar@mail.com", Role = role };
            var table = new TableRestaurant { NumeroTable = 5, Capacite = 4, EstActive = true };
            var plat = new Plat { Nom = "Pastilla", Prix = 95, Disponibilite = true };
            db.Clients.Add(client);
            db.Serveurs.Add(serveur);
            db.TablesRestaurant.Add(table);
            db.Plats.Add(plat);
            db.SaveChanges();

            var controller = CreerController(db, serveur.IdUtilisateur, "Serveur");
            var model = new CommandeFormViewModel
            {
                ModeCommande = ModeCommande.SUR_PLACE,
                ClientId = client.IdUtilisateur,
                TableRestaurantId = table.IdTable,
                Lignes = new List<LigneCommandeFormViewModel>
                {
                    new() { PlatId = plat.IdPlat, Quantite = 1 }
                }
            };

            var resultat = await controller.Create(model);

            var redirect = Assert.IsType<RedirectToActionResult>(resultat);
            Assert.Equal("Index", redirect.ActionName);
            var commande = Assert.Single(db.Commandes);
            Assert.Equal(serveur.IdUtilisateur, commande.ServeurId);
            Assert.Equal(table.IdTable, commande.TableRestaurantId);
        }

        [Fact]
        public async Task Client_ne_peut_pas_consulter_commande_d_un_autre_client()
        {
            using var db = TestDb.Creer();
            var client1 = new Client { Nom = "A", Prenom = "One", Email = "a@mail.com" };
            var client2 = new Client { Nom = "B", Prenom = "Two", Email = "b@mail.com" };
            db.Clients.AddRange(client1, client2);
            db.SaveChanges();

            var commande = new Commande
            {
                ClientId = client1.IdUtilisateur,
                ModeCommande = ModeCommande.A_EMPORTER,
                Total = 50
            };
            db.Commandes.Add(commande);
            db.SaveChanges();

            var controller = CreerController(db, client2.IdUtilisateur, "Client");
            var resultat = await controller.Details(commande.IdCommande);

            Assert.IsType<ForbidResult>(resultat);
        }

        [Fact]
        public async Task Index_filtre_par_statut_et_mode()
        {
            using var db = TestDb.Creer();
            var role = new Role { Nom = "Serveur" };
            db.Roles.Add(role);
            var client = new Client { Nom = "Alami", Prenom = "Sara", Email = "sara@mail.com" };
            var serveur = new Serveur { Nom = "Bennani", Prenom = "Omar", Email = "omar@mail.com", Role = role };
            db.Clients.Add(client);
            db.Serveurs.Add(serveur);
            db.SaveChanges();

            db.Commandes.AddRange(
                new Commande { ClientId = client.IdUtilisateur, ModeCommande = ModeCommande.SUR_PLACE, Statut = StatutCommande.EnAttente, Total = 50 },
                new Commande { ClientId = client.IdUtilisateur, ModeCommande = ModeCommande.A_EMPORTER, Statut = StatutCommande.Prete, Total = 80 }
            );
            db.SaveChanges();

            var controller = CreerController(db, serveur.IdUtilisateur, "Serveur");
            var resultat = await controller.Index(StatutCommande.Prete, ModeCommande.A_EMPORTER);

            var view = Assert.IsType<ViewResult>(resultat);
            var liste = Assert.IsAssignableFrom<IEnumerable<Commande>>(view.Model);
            var unique = Assert.Single(liste);
            Assert.Equal(StatutCommande.Prete, unique.Statut);
            Assert.Equal(ModeCommande.A_EMPORTER, unique.ModeCommande);
        }

        [Fact]
        public async Task DeleteConfirmed_supprime_la_commande()
        {
            using var db = TestDb.Creer();
            var role = new Role { Nom = "Gerant" };
            db.Roles.Add(role);
            var gerant = new Gerant { Nom = "Admin", Prenom = "G", Email = "g@mail.com", Role = role };
            var client = new Client { Nom = "Alami", Prenom = "Sara", Email = "sara@mail.com" };
            db.Gerants.Add(gerant);
            db.Clients.Add(client);
            db.SaveChanges();

            var commande = new Commande
            {
                ClientId = client.IdUtilisateur,
                ModeCommande = ModeCommande.A_EMPORTER,
                Total = 40
            };
            db.Commandes.Add(commande);
            db.SaveChanges();

            var controller = CreerController(db, gerant.IdUtilisateur, "Gerant");
            var resultat = await controller.DeleteConfirmed(commande.IdCommande);

            Assert.IsType<RedirectToActionResult>(resultat);
            Assert.Empty(db.Commandes);
        }

        [Fact]
        public async Task Une_commande_payee_n_est_pas_supprimee()
        {
            using var db = TestDb.Creer();
            var commande = new Commande
            {
                Client = new Client { Nom = "Alami", Prenom = "Sara", Email = "sara@mail.com" },
                Statut = StatutCommande.Servie,
                Vente = new Vente { MontantTotal = 100 }
            };
            db.Commandes.Add(commande);
            db.SaveChanges();

            await CreerController(db, 99, "Gerant").DeleteConfirmed(commande.IdCommande);

            Assert.Equal(1, db.Commandes.Count());
        }
    }
}
