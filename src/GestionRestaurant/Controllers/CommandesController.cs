using System.Security.Claims;
using GestionRestaurant.Data;
using GestionRestaurant.Models;
using GestionRestaurant.Services;
using GestionRestaurant.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace GestionRestaurant.Controllers
{
    [Authorize(Roles = "Client,Serveur,Gerant")]
    public class CommandesController : Controller
    {
        private readonly RestaurantContext _context;
        private readonly CommandeService _commandeService;

        public CommandesController(RestaurantContext context, CommandeService commandeService)
        {
            _context = context;
            _commandeService = commandeService;
        }

        // Liste complète pour Serveur et Gérant, avec filtres optionnels
        [Authorize(Roles = "Serveur,Gerant")]
        public async Task<IActionResult> Index(StatutCommande? statut = null, ModeCommande? mode = null)
        {
            var query = _context.Commandes
                .Include(c => c.Client)
                .Include(c => c.Serveur)
                .Include(c => c.TableRestaurant)
                .Include(c => c.Lignes)
                    .ThenInclude(l => l.Plat)
                .AsQueryable();

            if (statut.HasValue)
            {
                query = query.Where(c => c.Statut == statut.Value);
            }

            if (mode.HasValue)
            {
                query = query.Where(c => c.ModeCommande == mode.Value);
            }

            ViewBag.FiltreStatut = statut;
            ViewBag.FiltreMode = mode;

            var commandes = await query
                .OrderByDescending(c => c.DateCommande)
                .ToListAsync();

            return View(commandes);
        }

        // Liste des commandes du client connecté
        [Authorize(Roles = "Client")]
        public async Task<IActionResult> MesCommandes()
        {
            if (!TryGetUtilisateurId(out int clientId))
            {
                return Forbid();
            }

            var commandes = await _context.Commandes
                .Include(c => c.TableRestaurant)
                .Include(c => c.Serveur)
                .Include(c => c.Lignes)
                    .ThenInclude(l => l.Plat)
                .Where(c => c.ClientId == clientId)
                .OrderByDescending(c => c.DateCommande)
                .ToListAsync();

            return View(commandes);
        }

        // Détails d'une commande
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var commande = await _context.Commandes
                .Include(c => c.Client)
                .Include(c => c.Serveur)
                .Include(c => c.TableRestaurant)
                .Include(c => c.Lignes)
                    .ThenInclude(l => l.Plat)
                .Include(c => c.Vente)
                .FirstOrDefaultAsync(c => c.IdCommande == id.Value);

            if (commande == null)
            {
                return NotFound();
            }

            if (User.IsInRole("Client"))
            {
                if (!TryGetUtilisateurId(out int clientId) || commande.ClientId != clientId)
                {
                    return Forbid();
                }
            }

            return View(commande);
        }

        // GET: Passer une commande (Client, Serveur ou Gérant)
        public async Task<IActionResult> Create(ModeCommande? mode = null, int? tableId = null)
        {
            var model = new CommandeFormViewModel
            {
                ModeCommande = mode ?? ModeCommande.SUR_PLACE,
                TableRestaurantId = tableId
            };

            await ChargerListesFormulaireAsync(model);
            return View(model);
        }

        // POST: Passer une commande
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CommandeFormViewModel model)
        {
            int clientId;
            int? serveurId = null;

            if (User.IsInRole("Client"))
            {
                if (!TryGetUtilisateurId(out clientId))
                {
                    return Forbid();
                }
            }
            else
            {
                if (!model.ClientId.HasValue || model.ClientId.Value <= 0)
                {
                    ModelState.AddModelError(nameof(model.ClientId), "Veuillez sélectionner un client.");
                    clientId = 0;
                }
                else
                {
                    clientId = model.ClientId.Value;
                }

                if (User.IsInRole("Serveur") && TryGetUtilisateurId(out int currentServeurId))
                {
                    serveurId = currentServeurId;
                }
            }

            if (model.ModeCommande == ModeCommande.A_EMPORTER)
            {
                model.TableRestaurantId = null;
            }

            if (ModelState.IsValid)
            {
                var resultat = await _commandeService.CreerCommandeAsync(model, clientId, serveurId);
                if (resultat.Succes)
                {
                    TempData["Succes"] = $"Commande #{resultat.Commande!.IdCommande} enregistrée avec succès (Total : {resultat.Commande.Total:0.00} DH).";
                    if (User.IsInRole("Client"))
                    {
                        return RedirectToAction(nameof(MesCommandes));
                    }
                    return RedirectToAction(nameof(Index));
                }

                foreach (var erreur in resultat.Erreurs)
                {
                    ModelState.AddModelError(erreur.Champ, erreur.Message);
                }
            }

            await ChargerListesFormulaireAsync(model);
            return View(model);
        }

        // GET: Modifier une commande (Serveur ou Gérant)
        [Authorize(Roles = "Serveur,Gerant")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var commande = await _context.Commandes
                .Include(c => c.Lignes)
                .FirstOrDefaultAsync(c => c.IdCommande == id.Value);

            if (commande == null)
            {
                return NotFound();
            }

            var model = new CommandeFormViewModel
            {
                IdCommande = commande.IdCommande,
                ModeCommande = commande.ModeCommande,
                ClientId = commande.ClientId,
                TableRestaurantId = commande.TableRestaurantId,
                Statut = commande.Statut,
                Lignes = commande.Lignes.Select(l => new LigneCommandeFormViewModel
                {
                    PlatId = l.PlatId,
                    Quantite = l.Quantite,
                    Personnalisation = l.Personnalisation
                }).ToList()
            };

            if (model.Lignes.Count == 0)
            {
                model.Lignes.Add(new LigneCommandeFormViewModel());
            }

            await ChargerListesFormulaireAsync(model, commande.Lignes.Select(l => l.PlatId));
            return View(model);
        }

        // POST: Modifier une commande (Serveur ou Gérant)
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Serveur,Gerant")]
        public async Task<IActionResult> Edit(int id, CommandeFormViewModel model)
        {
            if (model.IdCommande.HasValue && model.IdCommande.Value != id)
            {
                return NotFound();
            }
            model.IdCommande = id;

            if (!model.ClientId.HasValue || model.ClientId.Value <= 0)
            {
                ModelState.AddModelError(nameof(model.ClientId), "Veuillez sélectionner un client.");
            }

            if (model.ModeCommande == ModeCommande.A_EMPORTER)
            {
                model.TableRestaurantId = null;
            }

            if (ModelState.IsValid && model.ClientId.HasValue)
            {
                var resultat = await _commandeService.ModifierCommandeAsync(id, model, model.ClientId.Value);
                if (resultat.Succes)
                {
                    TempData["Succes"] = $"Commande #{id} mise à jour avec succès.";
                    return RedirectToAction(nameof(Details), new { id });
                }

                foreach (var erreur in resultat.Erreurs)
                {
                    ModelState.AddModelError(erreur.Champ, erreur.Message);
                }
            }

            var platsExistants = await _context.LignesCommande
                .Where(l => l.CommandeId == id)
                .Select(l => l.PlatId)
                .ToListAsync();
            await ChargerListesFormulaireAsync(model, platsExistants);
            return View(model);
        }

        // POST: Changer le statut d'une commande (Serveur ou Gérant)
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Serveur,Gerant")]
        public async Task<IActionResult> ChangerStatut(int id, StatutCommande nouveauStatut, string? returnUrl = null)
        {
            var (succes, messageErreur) = await _commandeService.ChangerStatutAsync(id, nouveauStatut);
            if (succes)
            {
                TempData["Succes"] = $"Statut de la commande #{id} mis à jour : {CommandeService.LibelleStatut(nouveauStatut)}.";
            }
            else
            {
                TempData["Erreur"] = messageErreur;
            }

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }
            return RedirectToAction(nameof(Index));
        }

        // POST: Annuler une commande en attente (Client)
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Client")]
        public async Task<IActionResult> Annuler(int id)
        {
            if (!TryGetUtilisateurId(out int clientId))
            {
                return Forbid();
            }

            var (succes, messageErreur) = await _commandeService.AnnulerParClientAsync(id, clientId);
            if (succes)
            {
                TempData["Succes"] = $"Votre commande #{id} a été annulée.";
            }
            else
            {
                TempData["Erreur"] = messageErreur;
            }

            return RedirectToAction(nameof(MesCommandes));
        }

        // GET: Supprimer une commande (Serveur ou Gérant)
        [Authorize(Roles = "Serveur,Gerant")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var commande = await _context.Commandes
                .Include(c => c.Client)
                .Include(c => c.Serveur)
                .Include(c => c.TableRestaurant)
                .Include(c => c.Lignes)
                    .ThenInclude(l => l.Plat)
                .FirstOrDefaultAsync(c => c.IdCommande == id.Value);

            if (commande == null)
            {
                return NotFound();
            }

            return View(commande);
        }

        // POST: Confirmation de suppression
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Serveur,Gerant")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            // Une commande payée reste dans l'historique des ventes
            if (await _context.Ventes.AnyAsync(v => v.CommandeId == id))
            {
                TempData["Erreur"] = $"La commande #{id} est déjà payée, elle ne peut pas être supprimée.";
                return RedirectToAction(nameof(Index));
            }

            var commande = await _context.Commandes.FindAsync(id);
            if (commande != null)
            {
                _context.Commandes.Remove(commande);
                await _context.SaveChangesAsync();
                TempData["Succes"] = $"La commande #{id} a été supprimée.";
            }

            return RedirectToAction(nameof(Index));
        }

        private bool TryGetUtilisateurId(out int utilisateurId)
        {
            var claim = User?.FindFirstValue(ClaimTypes.NameIdentifier);
            return int.TryParse(claim, out utilisateurId);
        }

        private async Task ChargerListesFormulaireAsync(CommandeFormViewModel model, IEnumerable<int>? platsInclus = null)
        {
            if (!User.IsInRole("Client"))
            {
                var clients = await _context.Clients
                    .OrderBy(c => c.Nom)
                    .ThenBy(c => c.Prenom)
                    .ToListAsync();

                ViewBag.ClientId = new SelectList(clients, "IdUtilisateur", "NomComplet", model.ClientId);
            }

            var tables = await _context.TablesRestaurant
                .Where(t => t.EstActive)
                .OrderBy(t => t.NumeroTable)
                .Select(t => new
                {
                    t.IdTable,
                    Libelle = $"Table {t.NumeroTable} ({t.Capacite} places)"
                })
                .ToListAsync();

            ViewBag.TableRestaurantId = new SelectList(tables, "IdTable", "Libelle", model.TableRestaurantId);

            var inclus = platsInclus?.ToHashSet() ?? new HashSet<int>();
            var plats = await _context.Plats
                .Where(p => p.Disponibilite || inclus.Contains(p.IdPlat))
                .OrderBy(p => p.Nom)
                .ToListAsync();

            ViewBag.Plats = plats;
        }
    }
}
