using GestionRestaurant.Models;
using GestionRestaurant.Services;

namespace GestionRestaurant.Tests
{
    public class AuthServiceTests
    {
        // Ajoute un client "sara@mail.com" avec le mot de passe "secret123"
        private static Client AjouterClient(GestionRestaurant.Data.RestaurantContext db, AuthService auth)
        {
            var client = new Client { Nom = "Alami", Prenom = "Sara", Email = "sara@mail.com" };
            auth.DefinirMotDePasse(client, "secret123");
            db.Clients.Add(client);
            db.SaveChanges();
            return client;
        }

        [Fact]
        public void Le_mot_de_passe_est_enregistre_hashe()
        {
            using var db = TestDb.Creer();
            var auth = new AuthService(db);

            var client = AjouterClient(db, auth);

            Assert.NotEqual("secret123", client.MotDePasse);
            Assert.False(string.IsNullOrEmpty(client.MotDePasse));
        }

        [Fact]
        public void Connexion_avec_le_bon_mot_de_passe()
        {
            using var db = TestDb.Creer();
            var auth = new AuthService(db);
            AjouterClient(db, auth);

            var resultat = auth.Verifier("sara@mail.com", "secret123");

            Assert.NotNull(resultat);
            Assert.Equal("Sara", resultat!.Prenom);
        }

        [Fact]
        public void Connexion_refusee_avec_un_mauvais_mot_de_passe()
        {
            using var db = TestDb.Creer();
            var auth = new AuthService(db);
            AjouterClient(db, auth);

            Assert.Null(auth.Verifier("sara@mail.com", "mauvais"));
        }

        [Fact]
        public void Connexion_refusee_si_le_compte_n_existe_pas()
        {
            using var db = TestDb.Creer();
            var auth = new AuthService(db);

            Assert.Null(auth.Verifier("personne@mail.com", "secret123"));
        }

        [Fact]
        public void L_email_ne_depend_pas_des_majuscules_ni_des_espaces()
        {
            using var db = TestDb.Creer();
            var auth = new AuthService(db);
            AjouterClient(db, auth);

            Assert.True(auth.EmailExiste("  SARA@Mail.com "));
            Assert.NotNull(auth.Verifier("Sara@MAIL.com", "secret123"));
        }

        [Fact]
        public void EmailExiste_ignore_le_compte_en_cours_de_modification()
        {
            using var db = TestDb.Creer();
            var auth = new AuthService(db);
            var client = AjouterClient(db, auth);

            // Le client garde son email : ce n'est pas un doublon
            Assert.False(auth.EmailExiste("sara@mail.com", client.IdUtilisateur));
            // Un autre compte ne peut pas le prendre
            Assert.True(auth.EmailExiste("sara@mail.com", client.IdUtilisateur + 1));
        }

        [Fact]
        public void Le_type_du_compte_donne_le_bon_role()
        {
            Assert.Equal("Gerant", AuthService.TypeDe(new Gerant()));
            Assert.Equal("Serveur", AuthService.TypeDe(new Serveur()));
            Assert.Equal("Client", AuthService.TypeDe(new Client()));
        }
    }
}
