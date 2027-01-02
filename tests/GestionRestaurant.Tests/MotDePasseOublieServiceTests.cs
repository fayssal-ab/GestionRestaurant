using System.Net;
using System.Text.RegularExpressions;
using GestionRestaurant.Data;
using GestionRestaurant.Models;
using GestionRestaurant.Services;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging.Abstractions;

namespace GestionRestaurant.Tests
{
    public class MotDePasseOublieServiceTests
    {
        private readonly FakeEmailService email = new();

        private MotDePasseOublieService Creer(RestaurantContext db)
        {
            return new MotDePasseOublieService(db, new AuthService(db), email, new MemoryCache(new MemoryCacheOptions()),
                new EphemeralDataProtectionProvider(), NullLogger<MotDePasseOublieService>.Instance);
        }

        private static Client AjouterClient(RestaurantContext db, bool active = true)
        {
            var client = new Client { Nom = "Alami", Prenom = "Sara", Email = "sara@mail.com", EmailConfirme = active };
            new AuthService(db).DefinirMotDePasse(client, "ancien123");
            db.Clients.Add(client);
            db.SaveChanges();
            return client;
        }

        private static string Lien(string jeton) => $"https://test/?jeton={jeton}";

        private string JetonRecu() =>
            Regex.Match(WebUtility.HtmlDecode(email.Envoyes[^1].Contenu), "jeton=([^\"]+)").Groups[1].Value;

        [Fact]
        public async Task Le_lien_change_le_mot_de_passe_une_seule_fois()
        {
            using var db = TestDb.Creer();
            var service = Creer(db);
            AjouterClient(db);
            await service.EnvoyerLienAsync(" Sara@mail.com ", Lien);

            Assert.True(service.Changer(JetonRecu(), "nouveau123"));

            var auth = new AuthService(db);
            Assert.NotNull(auth.Verifier("sara@mail.com", "nouveau123"));
            Assert.Null(auth.Verifier("sara@mail.com", "ancien123"));
            Assert.False(service.Changer(JetonRecu(), "encore123"));
        }

        [Fact]
        public async Task Aucun_email_si_le_compte_est_inconnu_ou_pas_active()
        {
            using var db = TestDb.Creer();
            var service = Creer(db);
            AjouterClient(db, active: false);

            await service.EnvoyerLienAsync("inconnu@mail.com", Lien);
            await service.EnvoyerLienAsync("sara@mail.com", Lien);

            Assert.Empty(email.Envoyes);
        }

        [Fact]
        public async Task Un_seul_email_par_minute()
        {
            using var db = TestDb.Creer();
            var service = Creer(db);
            AjouterClient(db);

            await service.EnvoyerLienAsync("sara@mail.com", Lien);
            await service.EnvoyerLienAsync("sara@mail.com", Lien);

            Assert.Single(email.Envoyes);
        }

        [Fact]
        public void Un_lien_faux_ou_expire_est_refuse()
        {
            using var db = TestDb.Creer();
            var service = Creer(db);
            var client = AjouterClient(db);

            Assert.Null(service.Trouver(null));
            Assert.Null(service.Trouver("FAUX"));
            Assert.Null(service.Trouver(service.CreerJeton(client, TimeSpan.FromMinutes(-1))));
            Assert.NotNull(service.Trouver(service.CreerJeton(client, TimeSpan.FromMinutes(1))));
        }
    }
}
