using GestionRestaurant.Controllers;
using GestionRestaurant.Models;
using GestionRestaurant.Services;
using GestionRestaurant.ViewModels;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging.Abstractions;

namespace GestionRestaurant.Tests
{
    public class AccountControllerTests
    {
        [Fact]
        public async Task Connexion_refusee_si_le_compte_n_est_pas_active()
        {
            using var db = TestDb.Creer();
            var auth = new AuthService(db);
            var client = new Client { Nom = "Alami", Prenom = "Sara", Email = "sara@mail.com" };
            auth.DefinirMotDePasse(client, "secret123");
            db.Clients.Add(client);
            db.SaveChanges();

            var activation = new ActivationService(db, new FakeEmailService(), NullLogger<ActivationService>.Instance);
            var oubli = new MotDePasseOublieService(db, auth, new FakeEmailService(), new MemoryCache(new MemoryCacheOptions()),
                new EphemeralDataProtectionProvider(), NullLogger<MotDePasseOublieService>.Instance);
            var controller = new AccountController(db, auth, activation, oubli);
            var resultat = await controller.Login(new LoginViewModel { Email = "sara@mail.com", MotDePasse = "secret123" });

            Assert.IsType<ViewResult>(resultat);
            Assert.Contains("activé", controller.ModelState[""]!.Errors[0].ErrorMessage);
        }
    }
}
