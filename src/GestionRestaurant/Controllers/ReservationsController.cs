
using System.Security.Claims;
using GestionRestaurant.Data;
using GestionRestaurant.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace GestionRestaurant.Controllers
{
    [Authorize(Roles = "Serveur,Client")]
    public class ReservationsController : Controller
    {
        private readonly RestaurantContext _context;

        public ReservationsController(RestaurantContext context)
        {
            _context = context;
        }

        [Authorize(Roles = "Serveur")]
        public async Task<IActionResult> Index()
        {
            var reservations = await _context.Reservations
                .Include(r => r.Client)
                .Include(r => r.TableRestaurant)
                .ToListAsync();

            return View(reservations);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var reservation = await _context.Reservations
                .Include(r => r.Client)
                .Include(r => r.TableRestaurant)
                .FirstOrDefaultAsync(r => r.IdReservation == id);

            if (reservation == null)
                return NotFound();

            if (User.IsInRole("Client"))
            {
                int clientId = int.Parse(
                    User.FindFirstValue(ClaimTypes.NameIdentifier)!
                );

                if (reservation.ClientId != clientId)
                    return Forbid();
            }

            return View(reservation);
        }

        [Authorize(Roles = "Serveur,Client")]
        public async Task<IActionResult> Create(int? tableId)
        {
            await ChargerListes(null, tableId);
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Serveur,Client")]
        public async Task<IActionResult> Create(
            [Bind("DateHeure,HeureDebut,HeureFin,NombrePersonnes,ClientId,TableRestaurantId")]
    Reservation reservation)
        {
            if (User.IsInRole("Client"))
            {
                int clientId = int.Parse(
                    User.FindFirstValue(ClaimTypes.NameIdentifier)!
                );

                reservation.ClientId = clientId;
            }

            bool clientExiste = await _context.Clients
                .AnyAsync(c => c.IdUtilisateur == reservation.ClientId);

            if (!clientExiste)
            {
                ModelState.AddModelError(
                    "ClientId",
                    "Le client sélectionné n'existe pas."
                );
            }

            var table = await _context.TablesRestaurant
                .FirstOrDefaultAsync(t =>
                    t.IdTable == reservation.TableRestaurantId
                    && t.EstActive);

            if (table == null)
            {
                ModelState.AddModelError(
                    "TableRestaurantId",
                    "La table sélectionnée n'existe pas ou n'est pas active."
                );
            }
            else if (reservation.NombrePersonnes > table.Capacite)
            {
                ModelState.AddModelError(
                    "NombrePersonnes",
                    "Le nombre de personnes dépasse la capacité de la table."
                );
            }

            if (reservation.DateHeure.Date < DateTime.Today)
            {
                ModelState.AddModelError(
                    "DateHeure",
                    "La date de réservation ne peut pas être dans le passé."
                );
            }

            if (reservation.HeureDebut >= reservation.HeureFin)
            {
                ModelState.AddModelError(
                    "HeureFin",
                    "L'heure de fin doit être après l'heure de début."
                );
            }

            if (reservation.DateHeure.Date == DateTime.Today
                && reservation.HeureDebut <= DateTime.Now.TimeOfDay)
            {
                ModelState.AddModelError(
                    "HeureDebut",
                    "L'heure de début doit être dans le futur."
                );
            }

            if (table != null
                && reservation.HeureDebut < reservation.HeureFin
                && reservation.DateHeure.Date >= DateTime.Today)
            {
                bool chevauchement = await _context.Reservations
                    .AnyAsync(r =>
                        r.TableRestaurantId == reservation.TableRestaurantId
                        && r.DateHeure.Date == reservation.DateHeure.Date
                        && r.Statut != StatutReservation.Annulee
                        && reservation.HeureDebut < r.HeureFin
                        && reservation.HeureFin > r.HeureDebut
                    );

                if (chevauchement)
                {
                    ModelState.AddModelError(
                        "HeureDebut",
                        "Cette table est déjà réservée pendant cette période. Veuillez choisir un autre horaire."
                    );
                }
            }

            if (ModelState.IsValid)
            {
                reservation.Statut = StatutReservation.EnAttente;

                _context.Reservations.Add(reservation);
                await _context.SaveChangesAsync();

                if (User.IsInRole("Serveur"))
                    return RedirectToAction(nameof(Index));

                return RedirectToAction("Index", "Home");
            }

            await ChargerListes(
                reservation.ClientId,
                reservation.TableRestaurantId
            );

            return View(reservation);
        }


        [Authorize(Roles = "Serveur")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var reservation = await _context.Reservations.FindAsync(id.Value);

            if (reservation == null)
                return NotFound();

            await ChargerListes(
                reservation.ClientId,
                reservation.TableRestaurantId
            );

            return View(reservation);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Serveur")]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("DateHeure,HeureDebut,HeureFin,NombrePersonnes,Statut,ClientId,TableRestaurantId")]
    Reservation reservation)
        {
            var reservationExistante = await _context.Reservations
                .FirstOrDefaultAsync(r => r.IdReservation == id);

            if (reservationExistante == null)
                return NotFound();

            bool clientExiste = await _context.Clients
                .AnyAsync(c => c.IdUtilisateur == reservation.ClientId);

            if (!clientExiste)
            {
                ModelState.AddModelError(
                    "ClientId",
                    "Le client sélectionné n'existe pas."
                );
            }

            var table = await _context.TablesRestaurant
                .FirstOrDefaultAsync(t =>
                    t.IdTable == reservation.TableRestaurantId
                    && t.EstActive);

            if (table == null)
            {
                ModelState.AddModelError(
                    "TableRestaurantId",
                    "La table sélectionnée n'existe pas ou n'est pas active."
                );
            }
            else if (reservation.NombrePersonnes > table.Capacite)
            {
                ModelState.AddModelError(
                    "NombrePersonnes",
                    "Le nombre de personnes dépasse la capacité de la table."
                );
            }

            if (reservation.DateHeure.Date < DateTime.Today)
            {
                ModelState.AddModelError(
                    "DateHeure",
                    "La date de réservation ne peut pas être dans le passé."
                );
            }

            if (reservation.HeureDebut >= reservation.HeureFin)
            {
                ModelState.AddModelError(
                    "HeureFin",
                    "L'heure de fin doit être après l'heure de début."
                );
            }

            if (reservation.DateHeure.Date == DateTime.Today
                && reservation.HeureDebut <= DateTime.Now.TimeOfDay)
            {
                ModelState.AddModelError(
                    "HeureDebut",
                    "L'heure de début doit être dans le futur."
                );
            }

            if (table != null
                && reservation.HeureDebut < reservation.HeureFin
                && reservation.DateHeure.Date >= DateTime.Today)
            {
                bool chevauchement = await _context.Reservations
                    .AnyAsync(r =>
                        r.IdReservation != id
                        && r.TableRestaurantId == reservation.TableRestaurantId
                        && r.DateHeure.Date == reservation.DateHeure.Date
                        && r.Statut != StatutReservation.Annulee
                        && reservation.HeureDebut < r.HeureFin
                        && reservation.HeureFin > r.HeureDebut
                    );

                if (chevauchement)
                {
                    ModelState.AddModelError(
                        "HeureDebut",
                        "Cette table est déjà réservée pendant cette période. Veuillez choisir un autre horaire."
                    );
                }
            }

            if (ModelState.IsValid)
            {
                reservationExistante.DateHeure = reservation.DateHeure;
                reservationExistante.HeureDebut = reservation.HeureDebut;
                reservationExistante.HeureFin = reservation.HeureFin;
                reservationExistante.NombrePersonnes = reservation.NombrePersonnes;
                reservationExistante.Statut = reservation.Statut;
                reservationExistante.ClientId = reservation.ClientId;
                reservationExistante.TableRestaurantId = reservation.TableRestaurantId;

                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            reservation.IdReservation = id;

            await ChargerListes(
                reservation.ClientId,
                reservation.TableRestaurantId
            );

            return View(reservation);
        }

        [Authorize(Roles = "Serveur")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var reservation = await _context.Reservations
                .Include(r => r.Client)
                .Include(r => r.TableRestaurant)
                .FirstOrDefaultAsync(r => r.IdReservation == id);

            if (reservation == null)
                return NotFound();

            return View(reservation);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Serveur")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var reservation = await _context.Reservations.FindAsync(id);

            if (reservation != null)
            {
                _context.Reservations.Remove(reservation);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        private async Task ChargerListes(int? clientId = null, int? tableId = null)
        {
            if (User.IsInRole("Serveur"))
            {
                var clients = await _context.Clients.ToListAsync();

                ViewBag.ClientId = new SelectList(
                    clients,
                    "IdUtilisateur",
                    "NomComplet",
                    clientId
                );
            }

            var tables = await _context.TablesRestaurant
                .Where(t => t.EstActive)
                .ToListAsync();

            ViewBag.TableRestaurantId = new SelectList(
                tables,
                "IdTable",
                "NumeroTable",
                tableId
            );
        }
        [Authorize(Roles = "Client")]
        public async Task<IActionResult> MesReservations()
        {
            var idUtilisateur = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(idUtilisateur, out int clientId))
            {
                return Forbid();
            }

            var reservations = await _context.Reservations
                .Include(r => r.TableRestaurant)
                .Where(r => r.ClientId == clientId)
                .OrderByDescending(r => r.DateHeure)
                .ToListAsync();

            return View(reservations);
        }

        
        [HttpPost]
        [Authorize(Roles = "Client")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Annuler(int id)
        {
            var idUtilisateur = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(idUtilisateur, out int clientId))
                return Forbid();

            var reservation = await _context.Reservations
                .FirstOrDefaultAsync(r =>
                    r.IdReservation == id &&
                    r.ClientId == clientId);

            if (reservation == null)
                return NotFound();

            if (reservation.DateHeure <= DateTime.Now ||
                reservation.Statut == StatutReservation.Annulee)
            {
                TempData["Erreur"] = "Cette réservation ne peut pas être annulée.";
                return RedirectToAction(nameof(MesReservations));
            }

            reservation.Statut = StatutReservation.Annulee;

            await _context.SaveChangesAsync();

            TempData["Succes"] = "Votre réservation a été annulée avec succès.";

            return RedirectToAction(nameof(MesReservations));
        }

    }
}
