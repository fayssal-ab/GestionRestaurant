
using System.Diagnostics;
using System.Security.Claims;
using GestionRestaurant.Data;
using GestionRestaurant.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestionRestaurant.Controllers
{
    public class HomeController : Controller
    {
        private readonly RestaurantContext _context;

        public HomeController(RestaurantContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // Récupérer les tables actives
            var tables = await _context.TablesRestaurant
                .Where(t => t.EstActive)
                .OrderBy(t => t.NumeroTable)
                .ToListAsync();

            ViewBag.Tables = tables;
            ViewBag.NombreTables = tables.Count;

            // Informations pour le gérant
            if (User.IsInRole("Gerant"))
            {
                ViewBag.CommandesEnCours = await _context.Commandes
                    .CountAsync(c => c.Statut != StatutCommande.Servie && c.Statut != StatutCommande.Annulee);
            }

            // Informations pour le serveur
            if (User.IsInRole("Serveur"))
            {
                var reservations = await _context.Reservations
                    .Include(r => r.Client)
                    .Include(r => r.TableRestaurant)
                    .OrderByDescending(r => r.DateHeure)
                    .ToListAsync();

                ViewBag.NombreReservations = reservations.Count;

                ViewBag.ReservationsAujourdHui = reservations
                    .Count(r => r.DateHeure.Date == DateTime.Today);

                ViewBag.DernieresReservations = reservations
                    .Take(5)
                    .ToList();

                ViewBag.CommandesEnCours = await _context.Commandes
                    .CountAsync(c => c.Statut != StatutCommande.Servie && c.Statut != StatutCommande.Annulee);
            }

            // Informations pour le client connecté
            if (User.IsInRole("Client"))
            {
                var idUtilisateur = User.FindFirstValue(
                    ClaimTypes.NameIdentifier
                );

                if (int.TryParse(idUtilisateur, out int clientId))
                {
                    var mesReservations = await _context.Reservations
                        .Include(r => r.TableRestaurant)
                        .Where(r => r.ClientId == clientId)
                        .OrderByDescending(r => r.DateHeure)
                        .ToListAsync();

                    ViewBag.MesReservations = mesReservations;

                    ViewBag.MesCommandes = await _context.Commandes
                        .Include(c => c.TableRestaurant)
                        .Where(c => c.ClientId == clientId)
                        .OrderByDescending(c => c.DateCommande)
                        .Take(5)
                        .ToListAsync();
                }
            }

            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
    }
}
