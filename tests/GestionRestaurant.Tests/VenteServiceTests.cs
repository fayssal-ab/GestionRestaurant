using GestionRestaurant.Data;
using GestionRestaurant.Models;
using GestionRestaurant.Services;

namespace GestionRestaurant.Tests
{
    public class VenteServiceTests
    {
        private static Commande AjouterCommande(RestaurantContext db, StatutCommande statut, double total = 220)
        {
            var commande = new Commande
            {
                Client = new Client { Nom = "Alami", Prenom = "Sara", Email = "sara@mail.com" },
                ModeCommande = ModeCommande.A_EMPORTER,
                Statut = statut,
                Total = total
            };
            db.Commandes.Add(commande);
            db.SaveChanges();
            return commande;
        }

        [Fact]
        public async Task Une_commande_servie_donne_une_vente_et_sa_facture()
        {
            using var db = TestDb.Creer();
            var commande = AjouterCommande(db, StatutCommande.Servie);

            var (vente, erreur) = await new VenteService(db).EnregistrerAsync(commande.IdCommande, 10);

            Assert.Null(erreur);
            Assert.Equal(220, vente!.MontantTotal);
            var facture = Assert.Single(db.Factures);
            Assert.Equal(198, facture.MontantTTC);
            Assert.Equal(180, facture.MontantHT);
            Assert.Empty(new VenteService(db).CommandesAEncaisser());
        }

        [Fact]
        public async Task Une_commande_ne_se_paie_pas_deux_fois()
        {
            using var db = TestDb.Creer();
            var commande = AjouterCommande(db, StatutCommande.Servie);
            var service = new VenteService(db);
            await service.EnregistrerAsync(commande.IdCommande, 0);

            var (vente, erreur) = await service.EnregistrerAsync(commande.IdCommande, 0);

            Assert.Null(vente);
            Assert.NotNull(erreur);
            Assert.Equal(1, db.Ventes.Count());
        }

        [Theory]
        [InlineData(StatutCommande.EnAttente)]
        [InlineData(StatutCommande.Prete)]
        [InlineData(StatutCommande.Annulee)]
        public async Task Une_commande_non_servie_est_refusee(StatutCommande statut)
        {
            using var db = TestDb.Creer();
            var commande = AjouterCommande(db, statut);

            var (vente, _) = await new VenteService(db).EnregistrerAsync(commande.IdCommande, 0);

            Assert.Null(vente);
            Assert.Empty(db.Ventes);
        }

        [Theory]
        [InlineData(-1)]
        [InlineData(101)]
        [InlineData(double.NaN)]
        public async Task Une_remise_hors_limites_est_refusee(double remise)
        {
            using var db = TestDb.Creer();
            var commande = AjouterCommande(db, StatutCommande.Servie);

            var (vente, _) = await new VenteService(db).EnregistrerAsync(commande.IdCommande, remise);

            Assert.Null(vente);
        }
    }
}
