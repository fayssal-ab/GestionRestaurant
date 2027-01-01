using GestionRestaurant.Data;
using GestionRestaurant.Models;
using GestionRestaurant.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestionRestaurant.Controllers
{
    [Authorize(Roles = "Serveur,Gerant")]
    public class VentesController : Controller
    {
        private readonly RestaurantContext db;
        private readonly VenteService ventes;

        public VentesController(RestaurantContext context, VenteService venteService)
        {
            db = context;
            ventes = venteService;
        }

        // Consulter les ventes : réservé au gérant
        [Authorize(Roles = "Gerant")]
        public async Task<IActionResult> Index(DateTime? du, DateTime? au)
        {
            var requete = db.Ventes
                .Include(v => v.Facture)
                .Include(v => v.Commande!).ThenInclude(c => c.Client)
                .AsQueryable();

            if (du.HasValue)
            {
                var debut = du.Value.Date;
                requete = requete.Where(v => v.DateVente >= debut);
            }
            if (au.HasValue && au.Value.Date < DateTime.MaxValue.Date)
            {
                // Le dernier jour est compris en entier
                var fin = au.Value.Date.AddDays(1);
                requete = requete.Where(v => v.DateVente < fin);
            }

            ViewBag.Du = du?.ToString("yyyy-MM-dd");
            ViewBag.Au = au?.ToString("yyyy-MM-dd");
            return View(await requete.OrderByDescending(v => v.DateVente).ToListAsync());
        }

        // Les commandes servies qui attendent le paiement
        public async Task<IActionResult> AEncaisser()
        {
            var commandes = await ventes.CommandesAEncaisser()
                .Include(c => c.Client)
                .Include(c => c.TableRestaurant)
                .OrderBy(c => c.DateCommande)
                .ToListAsync();
            return View(commandes);
        }

        // ---------- Enregistrer une vente ----------

        public async Task<IActionResult> Create(int commandeId)
        {
            var commande = await ChargerCommande(commandeId);
            if (commande == null) return NotFound();
            if (commande.Vente != null)
            {
                return RedirectToAction(nameof(Facture), new { id = commande.Vente.IdVente });
            }
            if (commande.Statut != StatutCommande.Servie)
            {
                TempData["Erreur"] = "La commande doit être servie avant d'enregistrer la vente.";
                return RedirectToAction("Details", "Commandes", new { id = commandeId });
            }
            return View(commande);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int commandeId, double remise)
        {
            if (ModelState.IsValid)
            {
                var (vente, erreur) = await ventes.EnregistrerAsync(commandeId, remise);
                if (vente != null)
                {
                    TempData["Succes"] = "La vente est enregistrée.";
                    return RedirectToAction(nameof(Facture), new { id = vente.IdVente });
                }
                ModelState.AddModelError("", erreur!);
            }

            var commande = await ChargerCommande(commandeId);
            if (commande == null) return NotFound();
            return View(commande);
        }

        // ---------- Facture ----------

        public async Task<IActionResult> Facture(int id)
        {
            var vente = await db.Ventes
                .Include(v => v.Facture)
                .Include(v => v.Commande!).ThenInclude(c => c.Client)
                .Include(v => v.Commande!).ThenInclude(c => c.Serveur)
                .Include(v => v.Commande!).ThenInclude(c => c.TableRestaurant)
                .Include(v => v.Commande!).ThenInclude(c => c.Lignes).ThenInclude(l => l.Plat)
                .FirstOrDefaultAsync(v => v.IdVente == id);
            if (vente == null) return NotFound();
            return View(vente);
        }

        private Task<Commande?> ChargerCommande(int id)
        {
            return db.Commandes
                .Include(c => c.Client)
                .Include(c => c.TableRestaurant)
                .Include(c => c.Vente)
                .Include(c => c.Lignes).ThenInclude(l => l.Plat)
                .FirstOrDefaultAsync(c => c.IdCommande == id);
        }
    }
}
