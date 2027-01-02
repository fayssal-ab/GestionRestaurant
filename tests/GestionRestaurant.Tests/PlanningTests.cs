using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using GestionRestaurant.Controllers;
using GestionRestaurant.Data;
using GestionRestaurant.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GestionRestaurant.Tests
{
    public class PlanningTests
    {
        private static Serveur AjouterServeur(RestaurantContext db, string email)
        {
            var serveur = new Serveur { Nom = "Bennani", Prenom = "Omar", Email = email, Role = new Role { Nom = "Serveur" } };
            db.Serveurs.Add(serveur);
            db.SaveChanges();
            return serveur;
        }

        private static Horaire Lundi(int employeId, int debut, int fin) => new()
        {
            Jour = JourSemaine.Lundi,
            HeureDebut = TimeSpan.FromHours(debut),
            HeureFin = TimeSpan.FromHours(fin),
            EmployeId = employeId
        };

        [Fact]
        public void Deux_horaires_du_meme_employe_ne_se_chevauchent_pas()
        {
            using var db = TestDb.Creer();
            int id = AjouterServeur(db, "omar@mail.com").IdUtilisateur;
            int autre = AjouterServeur(db, "ali@mail.com").IdUtilisateur;

            Assert.IsType<RedirectToActionResult>(new HorairesController(db).Create(Lundi(id, 9, 13)));
            Assert.IsType<ViewResult>(new HorairesController(db).Create(Lundi(id, 12, 15)));
            // Juste après, ou pour un autre employé, c'est possible
            Assert.IsType<RedirectToActionResult>(new HorairesController(db).Create(Lundi(id, 13, 15)));
            Assert.IsType<RedirectToActionResult>(new HorairesController(db).Create(Lundi(autre, 9, 13)));
            Assert.Equal(3, db.Horaires.Count());
        }

        [Fact]
        public void La_fin_doit_etre_apres_le_debut()
        {
            var horaire = Lundi(1, 15, 9);
            var tache = new Tache { Description = "Nettoyer", EmployeId = 1, DateFin = DateTime.Today.AddDays(-1) };

            Assert.False(Validator.TryValidateObject(horaire, new ValidationContext(horaire), null, true));
            Assert.False(Validator.TryValidateObject(tache, new ValidationContext(tache), null, true));
        }

        [Fact]
        public void Un_employe_change_le_statut_de_ses_taches_seulement()
        {
            using var db = TestDb.Creer();
            var omar = AjouterServeur(db, "omar@mail.com");
            var ali = AjouterServeur(db, "ali@mail.com");
            var tache = new Tache { Description = "Nettoyer", EmployeId = omar.IdUtilisateur };
            db.Taches.Add(tache);
            db.SaveChanges();

            Assert.IsType<NotFoundResult>(Planning(db, ali).ChangerStatut(tache.IdTache, StatutTache.Terminee));
            Assert.Equal(StatutTache.AFaire, tache.Statut);

            Assert.IsType<RedirectToActionResult>(Planning(db, omar).ChangerStatut(tache.IdTache, StatutTache.Terminee));
            Assert.Equal(StatutTache.Terminee, tache.Statut);
        }

        private static PlanningController Planning(RestaurantContext db, Employe employe)
        {
            var identite = new ClaimsIdentity(new[] { new Claim(ClaimTypes.NameIdentifier, employe.IdUtilisateur.ToString()) }, "Test");
            return new PlanningController(db)
            {
                ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext { User = new ClaimsPrincipal(identite) } }
            };
        }
    }
}
