using GestionRestaurant.Data;
using GestionRestaurant.Models;
using GestionRestaurant.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace GestionRestaurant.Services
{
    public record ErreurValidation(string Champ, string Message);

    public class ResultatCommande
    {
        public bool Succes => Erreurs.Count == 0 && Commande != null;
        public Commande? Commande { get; init; }
        public List<ErreurValidation> Erreurs { get; init; } = new();
    }

    public class CommandeService
    {
        private readonly RestaurantContext _db;

        public CommandeService(RestaurantContext db)
        {
            _db = db;
        }

        public async Task<ResultatCommande> CreerCommandeAsync(CommandeFormViewModel model, int clientId, int? serveurId)
        {
            var erreurs = new List<ErreurValidation>();

            bool clientExiste = await _db.Clients.AnyAsync(c => c.IdUtilisateur == clientId);
            if (!clientExiste)
            {
                erreurs.Add(new ErreurValidation(nameof(model.ClientId), "Le client sélectionné n'existe pas."));
            }

            if (serveurId.HasValue)
            {
                bool serveurExiste = await _db.Serveurs.AnyAsync(s => s.IdUtilisateur == serveurId.Value);
                if (!serveurExiste)
                {
                    erreurs.Add(new ErreurValidation("", "Le serveur associé est introuvable."));
                }
            }

            int? tableId = await ValiderModeEtTableAsync(model.ModeCommande, model.TableRestaurantId, erreurs);
            var lignes = await ConstruireLignesAsync(model.Lignes, new HashSet<int>(), erreurs);

            if (erreurs.Count > 0)
            {
                return new ResultatCommande { Erreurs = erreurs };
            }

            var commande = new Commande
            {
                DateCommande = DateTime.Now,
                Statut = StatutCommande.EnAttente,
                ModeCommande = model.ModeCommande,
                ClientId = clientId,
                ServeurId = serveurId,
                TableRestaurantId = tableId,
                Lignes = lignes,
                Total = CalculerTotal(lignes)
            };

            _db.Commandes.Add(commande);
            await _db.SaveChangesAsync();

            return new ResultatCommande { Commande = commande };
        }

        public async Task<ResultatCommande> ModifierCommandeAsync(int idCommande, CommandeFormViewModel model, int clientId)
        {
            var commande = await _db.Commandes
                .Include(c => c.Lignes)
                .FirstOrDefaultAsync(c => c.IdCommande == idCommande);

            if (commande == null)
            {
                return new ResultatCommande
                {
                    Erreurs = { new ErreurValidation("", "La commande demandée est introuvable.") }
                };
            }

            var erreurs = new List<ErreurValidation>();

            if (commande.Statut == StatutCommande.Servie || commande.Statut == StatutCommande.Annulee)
            {
                erreurs.Add(new ErreurValidation("", "Une commande servie ou annulée ne peut plus être modifiée."));
                return new ResultatCommande { Erreurs = erreurs };
            }

            bool clientExiste = await _db.Clients.AnyAsync(c => c.IdUtilisateur == clientId);
            if (!clientExiste)
            {
                erreurs.Add(new ErreurValidation(nameof(model.ClientId), "Le client sélectionné n'existe pas."));
            }

            if (model.Statut != commande.Statut && !EstTransitionValide(commande.Statut, model.Statut))
            {
                erreurs.Add(new ErreurValidation(nameof(model.Statut), $"Transition de statut invalide ({LibelleStatut(commande.Statut)} → {LibelleStatut(model.Statut)})."));
            }

            int? tableId = await ValiderModeEtTableAsync(model.ModeCommande, model.TableRestaurantId, erreurs);
            var platsExistants = commande.Lignes.Select(l => l.PlatId).ToHashSet();
            var nouvellesLignes = await ConstruireLignesAsync(model.Lignes, platsExistants, erreurs);

            if (erreurs.Count > 0)
            {
                return new ResultatCommande { Erreurs = erreurs };
            }

            commande.ClientId = clientId;
            commande.ModeCommande = model.ModeCommande;
            commande.TableRestaurantId = tableId;
            commande.Statut = model.Statut;

            _db.LignesCommande.RemoveRange(commande.Lignes);
            commande.Lignes = nouvellesLignes;
            commande.Total = CalculerTotal(nouvellesLignes);

            await _db.SaveChangesAsync();

            return new ResultatCommande { Commande = commande };
        }

        public async Task<(bool Succes, string? MessageErreur)> ChangerStatutAsync(int idCommande, StatutCommande nouveauStatut)
        {
            var commande = await _db.Commandes.FindAsync(idCommande);
            if (commande == null)
            {
                return (false, "Commande introuvable.");
            }

            if (commande.Statut == nouveauStatut)
            {
                return (true, null);
            }

            if (!EstTransitionValide(commande.Statut, nouveauStatut))
            {
                return (false, $"Impossible de passer du statut « {LibelleStatut(commande.Statut)} » à « {LibelleStatut(nouveauStatut)} ».");
            }

            commande.Statut = nouveauStatut;
            await _db.SaveChangesAsync();
            return (true, null);
        }

        public async Task<(bool Succes, string? MessageErreur)> AnnulerParClientAsync(int idCommande, int clientId)
        {
            var commande = await _db.Commandes
                .FirstOrDefaultAsync(c => c.IdCommande == idCommande && c.ClientId == clientId);

            if (commande == null)
            {
                return (false, "Commande introuvable.");
            }

            if (commande.Statut != StatutCommande.EnAttente)
            {
                return (false, "Seule une commande en attente peut être annulée.");
            }

            commande.Statut = StatutCommande.Annulee;
            await _db.SaveChangesAsync();
            return (true, null);
        }

        public static double CalculerTotal(IEnumerable<LigneCommande> lignes)
        {
            return Math.Round(lignes.Sum(l => l.SousTotal), 2);
        }

        public static bool EstTransitionValide(StatutCommande actuel, StatutCommande cible)
        {
            if (actuel == cible) return true;

            return actuel switch
            {
                StatutCommande.EnAttente => cible is StatutCommande.Validee or StatutCommande.EnPreparation or StatutCommande.Annulee,
                StatutCommande.Validee => cible is StatutCommande.EnPreparation or StatutCommande.Prete or StatutCommande.Annulee,
                StatutCommande.EnPreparation => cible is StatutCommande.Prete or StatutCommande.Annulee,
                StatutCommande.Prete => cible is StatutCommande.Servie or StatutCommande.Annulee,
                StatutCommande.Servie => false,
                StatutCommande.Annulee => false,
                _ => false
            };
        }

        public static StatutCommande? StatutSuivant(StatutCommande actuel) => actuel switch
        {
            StatutCommande.EnAttente => StatutCommande.Validee,
            StatutCommande.Validee => StatutCommande.EnPreparation,
            StatutCommande.EnPreparation => StatutCommande.Prete,
            StatutCommande.Prete => StatutCommande.Servie,
            _ => null
        };

        public static string LibelleStatut(StatutCommande statut) => statut switch
        {
            StatutCommande.EnAttente => "En attente",
            StatutCommande.Validee => "Validée",
            StatutCommande.EnPreparation => "En préparation",
            StatutCommande.Prete => "Prête",
            StatutCommande.Servie => "Servie",
            StatutCommande.Annulee => "Annulée",
            _ => statut.ToString()
        };

        public static string ClasseBadgeStatut(StatutCommande statut) => statut switch
        {
            StatutCommande.EnAttente => "bg-secondary",
            StatutCommande.Validee => "bg-primary",
            StatutCommande.EnPreparation => "bg-warning text-dark",
            StatutCommande.Prete => "bg-info text-dark",
            StatutCommande.Servie => "bg-success",
            StatutCommande.Annulee => "bg-danger",
            _ => "bg-secondary"
        };

        public static string LibelleMode(ModeCommande mode) => mode switch
        {
            ModeCommande.SUR_PLACE => "Sur place",
            ModeCommande.A_EMPORTER => "À emporter",
            _ => mode.ToString()
        };

        private async Task<int?> ValiderModeEtTableAsync(ModeCommande mode, int? tableRestaurantId, List<ErreurValidation> erreurs)
        {
            if (mode == ModeCommande.A_EMPORTER)
            {
                return null;
            }

            if (!tableRestaurantId.HasValue || tableRestaurantId.Value <= 0)
            {
                erreurs.Add(new ErreurValidation(nameof(CommandeFormViewModel.TableRestaurantId), "Veuillez sélectionner une table pour une commande sur place."));
                return null;
            }

            bool tableValide = await _db.TablesRestaurant
                .AnyAsync(t => t.IdTable == tableRestaurantId.Value && t.EstActive);

            if (!tableValide)
            {
                erreurs.Add(new ErreurValidation(nameof(CommandeFormViewModel.TableRestaurantId), "La table sélectionnée n'existe pas ou n'est pas active."));
                return null;
            }

            return tableRestaurantId.Value;
        }

        private async Task<List<LigneCommande>> ConstruireLignesAsync(
            List<LigneCommandeFormViewModel>? lignesInput,
            HashSet<int> platsDejaDansCommande,
            List<ErreurValidation> erreurs)
        {
            var result = new List<LigneCommande>();

            if (lignesInput == null || lignesInput.Count == 0)
            {
                erreurs.Add(new ErreurValidation("", "Une commande doit contenir au moins un plat."));
                return result;
            }

            var platIds = lignesInput.Where(l => l.PlatId > 0).Select(l => l.PlatId).Distinct().ToList();
            var platsParId = await _db.Plats
                .Where(p => platIds.Contains(p.IdPlat))
                .ToDictionaryAsync(p => p.IdPlat);

            for (int i = 0; i < lignesInput.Count; i++)
            {
                var item = lignesInput[i];
                if (item.PlatId <= 0)
                {
                    erreurs.Add(new ErreurValidation($"Lignes[{i}].PlatId", "Veuillez sélectionner un plat."));
                    continue;
                }

                if (!platsParId.TryGetValue(item.PlatId, out var plat))
                {
                    erreurs.Add(new ErreurValidation($"Lignes[{i}].PlatId", "Le plat sélectionné n'existe pas."));
                    continue;
                }

                if (!plat.Disponibilite && !platsDejaDansCommande.Contains(plat.IdPlat))
                {
                    erreurs.Add(new ErreurValidation($"Lignes[{i}].PlatId", $"Le plat « {plat.Nom} » n'est pas disponible actuellement."));
                    continue;
                }

                if (item.Quantite < 1 || item.Quantite > 100)
                {
                    erreurs.Add(new ErreurValidation($"Lignes[{i}].Quantite", "La quantité doit être comprise entre 1 et 100."));
                    continue;
                }

                double sousTotal = Math.Round(item.Quantite * plat.Prix, 2);
                result.Add(new LigneCommande
                {
                    PlatId = plat.IdPlat,
                    Quantite = item.Quantite,
                    PrixUnitaire = plat.Prix,
                    SousTotal = sousTotal,
                    Personnalisation = string.IsNullOrWhiteSpace(item.Personnalisation)
                        ? null
                        : item.Personnalisation.Trim()
                });
            }

            if (result.Count == 0 && erreurs.Count == 0)
            {
                erreurs.Add(new ErreurValidation("", "Une commande doit contenir au moins un plat valide."));
            }

            return result;
        }
    }
}
