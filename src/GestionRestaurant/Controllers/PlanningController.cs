using System.Security.Claims;
using GestionRestaurant.Data;
using GestionRestaurant.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GestionRestaurant.Controllers
{
    // L'employé connecté voit ses propres horaires et ses tâches
    [Authorize(Roles = "Serveur,Gerant")]
    public class PlanningController : Controller
    {
        private readonly RestaurantContext db;

        public PlanningController(RestaurantContext context)
        {
            db = context;
        }

        public IActionResult Index()
        {
            int id = IdConnecte();
            ViewBag.Horaires = db.Horaires.Where(h => h.EmployeId == id).ToList()
                .OrderBy(h => h.Jour).ThenBy(h => h.HeureDebut).ToList();
            return View(db.Taches.Where(t => t.EmployeId == id).OrderBy(t => t.DateFin).ToList());
        }

        // L'employé fait avancer ses tâches, mais pas celles des autres
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ChangerStatut(int id, StatutTache statut)
        {
            if (!ModelState.IsValid || !Enum.IsDefined(statut)) return BadRequest();

            int employeId = IdConnecte();
            var tache = db.Taches.FirstOrDefault(t => t.IdTache == id && t.EmployeId == employeId);
            if (tache == null) return NotFound();

            tache.Statut = statut;
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        private int IdConnecte()
        {
            return int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        }
    }
}
