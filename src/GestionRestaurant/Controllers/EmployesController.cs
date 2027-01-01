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
    // Gestion des informations des employés : réservée au gérant
    [Authorize(Roles = "Gerant")]
    public class EmployesController : Controller
    {
        private readonly RestaurantContext db;
        private readonly AuthService auth;
        private readonly ActivationService activation;

        public EmployesController(RestaurantContext context, AuthService authService, ActivationService activationService)
        {
            db = context;
            auth = authService;
            activation = activationService;
        }

        // Liste des employés, avec une recherche par nom ou email
        public IActionResult Index(string? recherche)
        {
            var employes = db.Employes.Include(e => e.Role).AsQueryable();

            if (!string.IsNullOrWhiteSpace(recherche))
            {
                employes = employes.Where(e => e.Nom.Contains(recherche)
                                            || e.Prenom.Contains(recherche)
                                            || e.Email.Contains(recherche));
            }

            ViewBag.Recherche = recherche;
            return View(employes.OrderBy(e => e.Nom).ToList());
        }

        public IActionResult Details(int id)
        {
            var employe = db.Employes.Include(e => e.Role).FirstOrDefault(e => e.IdUtilisateur == id);
            if (employe == null) return NotFound();
            return View(employe);
        }

        // ---------- Ajouter ----------

        public IActionResult Create()
        {
            ChargerRoles();
            return View(new EmployeViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(EmployeViewModel model)
        {
            if (string.IsNullOrEmpty(model.MotDePasse))
            {
                ModelState.AddModelError("MotDePasse", "Le mot de passe est obligatoire");
            }
            if (auth.EmailExiste(model.Email))
            {
                ModelState.AddModelError("Email", "Cet email est déjà utilisé");
            }
            if (!ModelState.IsValid)
            {
                ChargerRoles();
                return View(model);
            }

            // On crée un Gerant ou un Serveur selon le type choisi
            Employe employe = model.Type == "Gerant" ? new Gerant() : new Serveur();
            CopierInfos(model, employe);
            auth.DefinirMotDePasse(employe, model.MotDePasse!);

            db.Employes.Add(employe);
            db.SaveChanges();

            // L'employé active son compte avec le lien reçu par email
            await EnvoyerActivation(employe);
            return RedirectToAction("Index");
        }

        // ---------- Modifier ----------

        public IActionResult Edit(int id)
        {
            var employe = db.Employes.Find(id);
            if (employe == null) return NotFound();

            var model = new EmployeViewModel
            {
                IdUtilisateur = employe.IdUtilisateur,
                Type = AuthService.TypeDe(employe),
                Nom = employe.Nom,
                Prenom = employe.Prenom,
                Email = employe.Email,
                Telephone = employe.Telephone,
                DateEmbauche = employe.DateEmbauche,
                Salaire = employe.Salaire,
                RoleId = employe.RoleId
            };
            ChargerRoles();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EmployeViewModel model)
        {
            var employe = db.Employes.Find(model.IdUtilisateur);
            if (employe == null) return NotFound();

            if (auth.EmailExiste(model.Email, employe.IdUtilisateur))
            {
                ModelState.AddModelError("Email", "Cet email est déjà utilisé");
            }
            if (!ModelState.IsValid)
            {
                model.Type = AuthService.TypeDe(employe);
                ChargerRoles();
                return View(model);
            }

            // Le type (Serveur / Gerant) ne change pas à la modification
            string ancienEmail = employe.Email;
            CopierInfos(model, employe);

            // Mot de passe vide = on garde l'ancien
            if (!string.IsNullOrEmpty(model.MotDePasse))
            {
                auth.DefinirMotDePasse(employe, model.MotDePasse);
            }

            db.SaveChanges();

            // Email corrigé avant l'activation : on envoie un lien à la nouvelle adresse
            if (!employe.EmailConfirme && employe.Email != ancienEmail)
            {
                await EnvoyerActivation(employe);
            }
            return RedirectToAction("Index");
        }

        // ---------- Supprimer ----------

        public IActionResult Delete(int id)
        {
            var employe = db.Employes.Include(e => e.Role).FirstOrDefault(e => e.IdUtilisateur == id);
            if (employe == null) return NotFound();
            return View(employe);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var employe = db.Employes.Include(e => e.Role).FirstOrDefault(e => e.IdUtilisateur == id);
            if (employe == null) return RedirectToAction("Index");

            // Le gérant connecté ne peut pas supprimer son propre compte
            int idConnecte = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            if (employe.IdUtilisateur == idConnecte)
            {
                ModelState.AddModelError("", "Vous ne pouvez pas supprimer votre propre compte.");
                return View("Delete", employe);
            }

            db.Employes.Remove(employe);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        // ---------- Méthodes utilisées par les actions ----------

        private async Task EnvoyerActivation(Employe employe)
        {
            bool envoye = await activation.EnvoyerLienAsync(employe,
                (id, jeton) => Url.Action("Activer", "Account", new { id, jeton }, Request.Scheme)!);

            if (envoye)
            {
                TempData["Succes"] = $"Un lien d'activation a été envoyé à {employe.Email}.";
            }
            else
            {
                TempData["Erreur"] = $"L'email d'activation n'est pas parti. {employe.NomComplet} peut demander un nouveau lien depuis la page de connexion.";
            }
        }

        // Liste déroulante des rôles dans le formulaire
        private void ChargerRoles()
        {
            ViewBag.Roles = new SelectList(db.Roles.OrderBy(r => r.Nom).ToList(), "IdRole", "Nom");
        }

        private static void CopierInfos(EmployeViewModel model, Employe employe)
        {
            employe.Nom = model.Nom;
            employe.Prenom = model.Prenom;
            employe.Email = AuthService.NormaliserEmail(model.Email);
            employe.Telephone = model.Telephone;
            employe.DateEmbauche = model.DateEmbauche;
            employe.Salaire = model.Salaire;
            employe.RoleId = model.RoleId;
        }
    }
}
