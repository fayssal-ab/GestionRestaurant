using GestionRestaurant.Data;
using GestionRestaurant.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace GestionRestaurant.Controllers
{
    [Authorize(Roles = "Gerant")]
    public class TachesController : Controller
    {
        private readonly RestaurantContext db;

        public TachesController(RestaurantContext context)
        {
            db = context;
        }

        public IActionResult Index(int? employeId, StatutTache? statut)
        {
            var taches = db.Taches.Include(t => t.Employe).AsQueryable();
            if (employeId.HasValue)
            {
                taches = taches.Where(t => t.EmployeId == employeId);
            }
            if (statut.HasValue)
            {
                taches = taches.Where(t => t.Statut == statut);
            }

            ChargerEmployes(employeId);
            ViewBag.Statut = statut;
            return View(taches.OrderBy(t => t.DateFin).ToList());
        }

        public IActionResult Create(int? employeId)
        {
            ChargerEmployes(employeId);
            return View(new Tache { EmployeId = employeId ?? 0 });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([Bind("Description,DateDebut,DateFin,Statut,EmployeId")] Tache tache)
        {
            VerifierEmploye(tache);
            if (!ModelState.IsValid)
            {
                ChargerEmployes(tache.EmployeId);
                return View(tache);
            }

            db.Taches.Add(tache);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            var tache = db.Taches.Find(id);
            if (tache == null) return NotFound();
            ChargerEmployes(tache.EmployeId);
            return View(tache);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit([Bind("IdTache,Description,DateDebut,DateFin,Statut,EmployeId")] Tache model)
        {
            var tache = db.Taches.Find(model.IdTache);
            if (tache == null) return NotFound();

            VerifierEmploye(model);
            if (!ModelState.IsValid)
            {
                ChargerEmployes(model.EmployeId);
                return View(model);
            }

            tache.Description = model.Description;
            tache.DateDebut = model.DateDebut;
            tache.DateFin = model.DateFin;
            tache.Statut = model.Statut;
            tache.EmployeId = model.EmployeId;
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            var tache = db.Taches.Include(t => t.Employe).FirstOrDefault(t => t.IdTache == id);
            if (tache == null) return NotFound();
            return View(tache);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var tache = db.Taches.Find(id);
            if (tache != null)
            {
                db.Taches.Remove(tache);
                db.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        private void VerifierEmploye(Tache tache)
        {
            if (!db.Employes.Any(e => e.IdUtilisateur == tache.EmployeId))
            {
                ModelState.AddModelError("EmployeId", "Choisissez un employé");
            }
        }

        private void ChargerEmployes(int? choisi)
        {
            ViewBag.Employes = new SelectList(db.Employes.OrderBy(e => e.Nom).ToList(), "IdUtilisateur", "NomComplet", choisi);
        }
    }
}
