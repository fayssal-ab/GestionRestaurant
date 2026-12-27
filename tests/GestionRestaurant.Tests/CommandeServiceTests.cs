using GestionRestaurant.Data;
using GestionRestaurant.Models;
using GestionRestaurant.Services;
using GestionRestaurant.ViewModels;

namespace GestionRestaurant.Tests
{
    public class CommandeServiceTests
    {
        private static (Client client, Serveur serveur, TableRestaurant tableActive, TableRestaurant tableInactive, Plat tajine, Plat jus, Plat platIndispo) SeedBase(RestaurantContext db)
        {
            var role = new Role { Nom = "Serveur" };
            db.Roles.Add(role);

            var client = new Client { Nom = "Alami", Prenom = "Sara", Email = "sara@mail.com" };
            var serveur = new Serveur { Nom = "Bennani", Prenom = "Omar", Email = "omar@mail.com", Role = role };
            db.Clients.Add(client);
            db.Serveurs.Add(serveur);

            var tableActive = new TableRestaurant { NumeroTable = 1, Capacite = 4, EstActive = true };
            var tableInactive = new TableRestaurant { NumeroTable = 2, Capacite = 2, EstActive = false };
            db.TablesRestaurant.AddRange(tableActive, tableInactive);

            var tajine = new Plat { Nom = "Tajine Poulet", Prix = 85.5, Disponibilite = true };
            var jus = new Plat { Nom = "Jus d'Orange", Prix = 20, Disponibilite = true };
            var platIndispo = new Plat { Nom = "Homard", Prix = 300, Disponibilite = false };
            db.Plats.AddRange(tajine, jus, platIndispo);

            db.SaveChanges();
            return (client, serveur, tableActive, tableInactive, tajine, jus, platIndispo);
        }

        [Fact]
        public async Task Creer_commande_sur_place_calcule_sous_totaux_total_et_statut_en_attente()
        {
            using var db = TestDb.Creer();
            var (client, serveur, tableActive, _, tajine, jus, _) = SeedBase(db);
            var service = new CommandeService(db);

            var model = new CommandeFormViewModel
            {
                ModeCommande = ModeCommande.SUR_PLACE,
                TableRestaurantId = tableActive.IdTable,
                Lignes = new List<LigneCommandeFormViewModel>
                {
                    new() { PlatId = tajine.IdPlat, Quantite = 2, Personnalisation = "  Sans olives  " },
                    new() { PlatId = jus.IdPlat, Quantite = 3, Personnalisation = null }
                }
            };

            var resultat = await service.CreerCommandeAsync(model, client.IdUtilisateur, serveur.IdUtilisateur);

            Assert.True(resultat.Succes);
            Assert.NotNull(resultat.Commande);
            Assert.Equal(StatutCommande.EnAttente, resultat.Commande!.Statut);
            Assert.Equal(ModeCommande.SUR_PLACE, resultat.Commande.ModeCommande);
            Assert.Equal(tableActive.IdTable, resultat.Commande.TableRestaurantId);
            Assert.Equal(serveur.IdUtilisateur, resultat.Commande.ServeurId);
            Assert.Equal(231.0, resultat.Commande.Total); // 2 * 85.5 + 3 * 20
            Assert.Equal(2, resultat.Commande.Lignes.Count);
            Assert.Equal(171.0, resultat.Commande.Lignes[0].SousTotal);
            Assert.Equal("Sans olives", resultat.Commande.Lignes[0].Personnalisation);
        }

        [Fact]
        public async Task Creer_commande_a_emporter_efface_la_table_et_fonctionne_sans_table()
        {
            using var db = TestDb.Creer();
            var (client, _, tableActive, _, tajine, _, _) = SeedBase(db);
            var service = new CommandeService(db);

            var model = new CommandeFormViewModel
            {
                ModeCommande = ModeCommande.A_EMPORTER,
                TableRestaurantId = tableActive.IdTable, // doit être ignorée à emporter
                Lignes = new List<LigneCommandeFormViewModel>
                {
                    new() { PlatId = tajine.IdPlat, Quantite = 1 }
                }
            };

            var resultat = await service.CreerCommandeAsync(model, client.IdUtilisateur, null);

            Assert.True(resultat.Succes);
            Assert.Equal(ModeCommande.A_EMPORTER, resultat.Commande!.ModeCommande);
            Assert.Null(resultat.Commande.TableRestaurantId);
            Assert.Null(resultat.Commande.ServeurId);
        }

        [Fact]
        public async Task Creer_commande_sur_place_sans_table_est_refusee()
        {
            using var db = TestDb.Creer();
            var (client, _, _, _, tajine, _, _) = SeedBase(db);
            var service = new CommandeService(db);

            var model = new CommandeFormViewModel
            {
                ModeCommande = ModeCommande.SUR_PLACE,
                TableRestaurantId = null,
                Lignes = new List<LigneCommandeFormViewModel>
                {
                    new() { PlatId = tajine.IdPlat, Quantite = 1 }
                }
            };

            var resultat = await service.CreerCommandeAsync(model, client.IdUtilisateur, null);

            Assert.False(resultat.Succes);
            Assert.Contains(resultat.Erreurs, e => e.Champ == nameof(CommandeFormViewModel.TableRestaurantId));
            Assert.Equal(0, db.Commandes.Count());
        }

        [Fact]
        public async Task Creer_commande_avec_table_inactive_est_refusee()
        {
            using var db = TestDb.Creer();
            var (client, _, _, tableInactive, tajine, _, _) = SeedBase(db);
            var service = new CommandeService(db);

            var model = new CommandeFormViewModel
            {
                ModeCommande = ModeCommande.SUR_PLACE,
                TableRestaurantId = tableInactive.IdTable,
                Lignes = new List<LigneCommandeFormViewModel>
                {
                    new() { PlatId = tajine.IdPlat, Quantite = 1 }
                }
            };

            var resultat = await service.CreerCommandeAsync(model, client.IdUtilisateur, null);

            Assert.False(resultat.Succes);
            Assert.Equal(0, db.Commandes.Count());
        }

        [Fact]
        public async Task Creer_commande_avec_plat_indisponible_est_refusee()
        {
            using var db = TestDb.Creer();
            var (client, _, tableActive, _, _, _, platIndispo) = SeedBase(db);
            var service = new CommandeService(db);

            var model = new CommandeFormViewModel
            {
                ModeCommande = ModeCommande.SUR_PLACE,
                TableRestaurantId = tableActive.IdTable,
                Lignes = new List<LigneCommandeFormViewModel>
                {
                    new() { PlatId = platIndispo.IdPlat, Quantite = 1 }
                }
            };

            var resultat = await service.CreerCommandeAsync(model, client.IdUtilisateur, null);

            Assert.False(resultat.Succes);
            Assert.Equal(0, db.Commandes.Count());
        }

        [Fact]
        public async Task Creer_commande_sans_lignes_est_refusee()
        {
            using var db = TestDb.Creer();
            var (client, _, tableActive, _, _, _, _) = SeedBase(db);
            var service = new CommandeService(db);

            var model = new CommandeFormViewModel
            {
                ModeCommande = ModeCommande.SUR_PLACE,
                TableRestaurantId = tableActive.IdTable,
                Lignes = new List<LigneCommandeFormViewModel>()
            };

            var resultat = await service.CreerCommandeAsync(model, client.IdUtilisateur, null);

            Assert.False(resultat.Succes);
            Assert.Equal(0, db.Commandes.Count());
        }

        [Fact]
        public async Task Modifier_commande_recalcule_total_et_lignes()
        {
            using var db = TestDb.Creer();
            var (client, _, tableActive, _, tajine, jus, _) = SeedBase(db);
            var service = new CommandeService(db);

            var creation = await service.CreerCommandeAsync(new CommandeFormViewModel
            {
                ModeCommande = ModeCommande.SUR_PLACE,
                TableRestaurantId = tableActive.IdTable,
                Lignes = new List<LigneCommandeFormViewModel>
                {
                    new() { PlatId = tajine.IdPlat, Quantite = 1 }
                }
            }, client.IdUtilisateur, null);

            var modif = await service.ModifierCommandeAsync(
                creation.Commande!.IdCommande,
                new CommandeFormViewModel
                {
                    ModeCommande = ModeCommande.A_EMPORTER,
                    Statut = StatutCommande.Validee,
                    Lignes = new List<LigneCommandeFormViewModel>
                    {
                        new() { PlatId = jus.IdPlat, Quantite = 4, Personnalisation = "Sans sucre" }
                    }
                },
                client.IdUtilisateur);

            Assert.True(modif.Succes);
            Assert.Equal(ModeCommande.A_EMPORTER, modif.Commande!.ModeCommande);
            Assert.Null(modif.Commande.TableRestaurantId);
            Assert.Equal(StatutCommande.Validee, modif.Commande.Statut);
            Assert.Equal(80.0, modif.Commande.Total);
            Assert.Single(modif.Commande.Lignes);
            Assert.Equal("Sans sucre", modif.Commande.Lignes[0].Personnalisation);
        }

        [Fact]
        public async Task Transitions_statut_valides_et_invalides()
        {
            using var db = TestDb.Creer();
            var (client, _, tableActive, _, tajine, _, _) = SeedBase(db);
            var service = new CommandeService(db);

            var creation = await service.CreerCommandeAsync(new CommandeFormViewModel
            {
                ModeCommande = ModeCommande.SUR_PLACE,
                TableRestaurantId = tableActive.IdTable,
                Lignes = new List<LigneCommandeFormViewModel>
                {
                    new() { PlatId = tajine.IdPlat, Quantite = 1 }
                }
            }, client.IdUtilisateur, null);

            int id = creation.Commande!.IdCommande;

            Assert.True((await service.ChangerStatutAsync(id, StatutCommande.Validee)).Succes);
            Assert.True((await service.ChangerStatutAsync(id, StatutCommande.EnPreparation)).Succes);
            Assert.True((await service.ChangerStatutAsync(id, StatutCommande.Prete)).Succes);
            Assert.True((await service.ChangerStatutAsync(id, StatutCommande.Servie)).Succes);

            // Une commande servie ne peut plus revenir en arrière ni être annulée
            var retour = await service.ChangerStatutAsync(id, StatutCommande.Annulee);
            Assert.False(retour.Succes);
        }

        [Fact]
        public async Task Client_ne_peut_annuler_que_sa_propre_commande_en_attente()
        {
            using var db = TestDb.Creer();
            var (client, _, tableActive, _, tajine, _, _) = SeedBase(db);
            var autreClient = new Client { Nom = "Tazi", Prenom = "Karim", Email = "karim@mail.com" };
            db.Clients.Add(autreClient);
            db.SaveChanges();

            var service = new CommandeService(db);
            var creation = await service.CreerCommandeAsync(new CommandeFormViewModel
            {
                ModeCommande = ModeCommande.SUR_PLACE,
                TableRestaurantId = tableActive.IdTable,
                Lignes = new List<LigneCommandeFormViewModel>
                {
                    new() { PlatId = tajine.IdPlat, Quantite = 1 }
                }
            }, client.IdUtilisateur, null);

            int id = creation.Commande!.IdCommande;

            // Un autre client ne peut pas annuler
            var parAutre = await service.AnnulerParClientAsync(id, autreClient.IdUtilisateur);
            Assert.False(parAutre.Succes);

            // Le propriétaire peut annuler tant qu'elle est en attente
            var parProprio = await service.AnnulerParClientAsync(id, client.IdUtilisateur);
            Assert.True(parProprio.Succes);
            Assert.Equal(StatutCommande.Annulee, db.Commandes.Find(id)!.Statut);

            // Une fois annulée, ne peut plus être ré-annulée
            var deuxiemeFois = await service.AnnulerParClientAsync(id, client.IdUtilisateur);
            Assert.False(deuxiemeFois.Succes);
        }
    }
}
