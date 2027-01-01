using GestionRestaurant.Data;
using GestionRestaurant.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace GestionRestaurant.Controllers
{
    [Authorize(Roles = "Gerant")]
    public class HorairesController : Controller
    {
        private readonly RestaurantContext db;

        public HorairesController(RestaurantContext context)
        {
            db = context;
        }

        public IActionResult Index(int? employeId)
        {
            var horaires = db.Horaires.Include(h => h.Employe).AsQueryable();
            if (employeId.HasValue)
            {
                horaires = horaires.Where(h => h.EmployeId == employeId);
            }

            ChargerEmployes(employeId);
            // Le jour est enregistré en texte : on trie après la lecture pour garder l'ordre de la semaine
            return View(horaires.ToList().OrderBy(h => h.Jour).ThenBy(h => h.HeureDebut).ToList());
        }

        public IActionResult Create(int? employeId)
        {
            ChargerEmployes(employeId);
            return View(new Horaire
            {
                EmployeId = employeId ?? 0,
                HeureDebut = new TimeSpan(9, 0, 0),
                HeureFin = new TimeSpan(17, 0, 0)
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([Bind("Jour,HeureDebut,HeureFin,EmployeId")] Horaire horaire)
        {
            Verifier(horaire);
            if (!ModelState.IsValid)
            {
                ChargerEmployes(horaire.EmployeId);
                return View(horaire);
            }

            db.Horaires.Add(horaire);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            var horaire = db.Horaires.Find(id);
            if (horaire == null) return NotFound();
            ChargerEmployes(horaire.EmployeId);
            return View(horaire);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit([Bind("IdHoraire,Jour,HeureDebut,HeureFin,EmployeId")] Horaire model)
        {
            var horaire = db.Horaires.Find(model.IdHoraire);
            if (horaire == null) return NotFound();

            Verifier(model);
            if (!ModelState.IsValid)
            {
                ChargerEmployes(model.EmployeId);
                return View(model);
            }

            horaire.Jour = model.Jour;
            horaire.HeureDebut = model.HeureDebut;
            horaire.HeureFin = model.HeureFin;
            horaire.EmployeId = model.EmployeId;
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            var horaire = db.Horaires.Include(h => h.Employe).FirstOrDefault(h => h.IdHoraire == id);
            if (horaire == null) return NotFound();
            return View(horaire);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var horaire = db.Horaires.Find(id);
            if (horaire != null)
            {
                db.Horaires.Remove(horaire);
                db.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        // L'employé doit exister et ne pas avoir deux créneaux en même temps
        private void Verifier(Horaire horaire)
        {
            if (!db.Employes.Any(e => e.IdUtilisateur == horaire.EmployeId))
            {
                ModelState.AddModelError("EmployeId", "Choisissez un employé");
                return;
            }

            bool chevauchement = db.Horaires.Any(h => h.IdHoraire != horaire.IdHoraire
                                                   && h.EmployeId == horaire.EmployeId
                                                   && h.Jour == horaire.Jour
                                                   && h.HeureDebut < horaire.HeureFin
                                                   && h.HeureFin > horaire.HeureDebut);
            if (chevauchement)
            {
                ModelState.AddModelError("HeureDebut", "Cet employé a déjà un horaire pendant cette période");
            }
        }

        private void ChargerEmployes(int? choisi)
        {
            ViewBag.Employes = new SelectList(db.Employes.OrderBy(e => e.Nom).ToList(), "IdUtilisateur", "NomComplet", choisi);
        }
    }
}
