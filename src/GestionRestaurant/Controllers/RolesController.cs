using GestionRestaurant.Data;
using GestionRestaurant.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestionRestaurant.Controllers
{
    // Seul le gérant peut gérer les rôles
    [Authorize(Roles = "Gerant")]
    public class RolesController : Controller
    {
        private readonly RestaurantContext db;

        public RolesController(RestaurantContext context)
        {
            db = context;
        }

        // Liste des rôles avec le nombre d'employés de chacun
        public IActionResult Index()
        {
            var roles = db.Roles.Include(r => r.Employes).OrderBy(r => r.Nom).ToList();
            return View(roles);
        }

        public IActionResult Create()
        {
            return View(new Role());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Role role)
        {
            if (db.Roles.Any(r => r.Nom == role.Nom))
            {
                ModelState.AddModelError("Nom", "Ce rôle existe déjà");
            }
            if (!ModelState.IsValid) return View(role);

            db.Roles.Add(role);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            var role = db.Roles.Find(id);
            if (role == null) return NotFound();
            return View(role);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Role role)
        {
            if (db.Roles.Any(r => r.Nom == role.Nom && r.IdRole != role.IdRole))
            {
                ModelState.AddModelError("Nom", "Ce rôle existe déjà");
            }
            if (!ModelState.IsValid) return View(role);

            db.Roles.Update(role);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            var role = db.Roles.Include(r => r.Employes).FirstOrDefault(r => r.IdRole == id);
            if (role == null) return NotFound();
            return View(role);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var role = db.Roles.Include(r => r.Employes).FirstOrDefault(r => r.IdRole == id);
            if (role == null) return RedirectToAction("Index");

            // Un rôle utilisé par des employés ne peut pas être supprimé
            if (role.Employes.Any())
            {
                ModelState.AddModelError("", "Impossible : " + role.Employes.Count + " employé(s) ont ce rôle.");
                return View("Delete", role);
            }

            db.Roles.Remove(role);
            db.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
