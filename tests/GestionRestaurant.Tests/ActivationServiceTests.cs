using GestionRestaurant.Data;
using GestionRestaurant.Models;
using GestionRestaurant.Services;
using Microsoft.Extensions.Logging.Abstractions;

namespace GestionRestaurant.Tests
{
    public class ActivationServiceTests
    {
        private readonly FakeEmailService email = new();

        private ActivationService Creer(RestaurantContext db)
        {
            return new ActivationService(db, email, NullLogger<ActivationService>.Instance);
        }

        private static Client AjouterClient(RestaurantContext db)
        {
            var client = new Client { Nom = "Alami", Prenom = "Sara", Email = "sara@mail.com" };
            db.Clients.Add(client);
            db.SaveChanges();
            return client;
        }

        private static string Lien(int id, string jeton) => $"https://test/Account/Activer?id={id}&jeton={jeton}";

        [Fact]
        public async Task Le_lien_recu_par_email_active_le_compte()
        {
            using var db = TestDb.Creer();
            var service = Creer(db);
            var client = AjouterClient(db);

            Assert.True(await service.EnvoyerLienAsync(client, Lien));
            Assert.False(client.EmailConfirme);
            Assert.Equal("sara@mail.com", Assert.Single(email.Envoyes).Destinataire);
            Assert.NotEqual(email.DernierJeton, client.JetonActivation);

            Assert.True(await service.ActiverAsync(client.IdUtilisateur, email.DernierJeton));
            Assert.True(client.EmailConfirme);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("FAUX")]
        public async Task Un_mauvais_jeton_est_refuse(string? jeton)
        {
            using var db = TestDb.Creer();
            var service = Creer(db);
            var client = AjouterClient(db);
            await service.EnvoyerLienAsync(client, Lien);

            Assert.False(await service.ActiverAsync(client.IdUtilisateur, jeton));
            Assert.False(client.EmailConfirme);
        }

        [Fact]
        public async Task Un_jeton_expire_est_refuse()
        {
            using var db = TestDb.Creer();
            var service = Creer(db);
            var client = AjouterClient(db);
            await service.EnvoyerLienAsync(client, Lien);
            client.JetonExpiration = DateTime.UtcNow.AddMinutes(-1);
            db.SaveChanges();

            Assert.False(await service.ActiverAsync(client.IdUtilisateur, email.DernierJeton));
        }

        [Fact]
        public async Task Un_nouveau_lien_remplace_l_ancien()
        {
            using var db = TestDb.Creer();
            var service = Creer(db);
            var client = AjouterClient(db);
            await service.EnvoyerLienAsync(client, Lien);
            string ancien = email.DernierJeton;
            await service.EnvoyerLienAsync(client, Lien);

            Assert.False(await service.ActiverAsync(client.IdUtilisateur, ancien));
            Assert.True(await service.ActiverAsync(client.IdUtilisateur, email.DernierJeton));
        }

        [Fact]
        public async Task On_attend_une_minute_avant_un_nouvel_envoi()
        {
            using var db = TestDb.Creer();
            var service = Creer(db);
            var client = AjouterClient(db);
            Assert.True(ActivationService.PeutRenvoyer(client));

            await service.EnvoyerLienAsync(client, Lien);
            Assert.False(ActivationService.PeutRenvoyer(client));

            client.JetonExpiration = DateTime.UtcNow.AddHours(23);
            Assert.True(ActivationService.PeutRenvoyer(client));
        }

        [Fact]
        public async Task Si_l_email_ne_part_pas_on_peut_reessayer_tout_de_suite()
        {
            using var db = TestDb.Creer();
            email.EnPanne = true;
            var client = AjouterClient(db);

            Assert.False(await Creer(db).EnvoyerLienAsync(client, Lien));
            Assert.True(ActivationService.PeutRenvoyer(client));
        }
    }
}
