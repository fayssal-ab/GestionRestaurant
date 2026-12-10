using System.Security.Claims;
using GestionRestaurant.Data;
using GestionRestaurant.Models;
using GestionRestaurant.Services;
using GestionRestaurant.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GestionRestaurant.Controllers
{
    public class AccountController : Controller
    {
        private readonly RestaurantContext db;
        private readonly AuthService auth;

        public AccountController(RestaurantContext context, AuthService authService)
        {
            db = context;
            auth = authService;
        }

        // ---------- Inscription (clients) ----------

        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (auth.EmailExiste(model.Email))
            {
                ModelState.AddModelError("Email", "Cet email est déjà utilisé");
            }
            if (!ModelState.IsValid) return View(model);

            var client = new Client
            {
                Nom = model.Nom,
                Prenom = model.Prenom,
                Email = AuthService.NormaliserEmail(model.Email),
                Telephone = model.Telephone,
                Adresse = model.Adresse
            };
            auth.DefinirMotDePasse(client, model.MotDePasse);

            db.Clients.Add(client);
            db.SaveChanges();

            // Le client est connecté directement après l'inscription
            await Connecter(client);
            return RedirectToAction("Index", "Home");
        }

        // ---------- Connexion / déconnexion ----------

        public IActionResult Login(string? returnUrl = null)
        {
            return View(new LoginViewModel { ReturnUrl = returnUrl });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var utilisateur = auth.Verifier(model.Email, model.MotDePasse);
            if (utilisateur == null)
            {
                // Même message dans les deux cas pour ne pas dire si l'email existe
                ModelState.AddModelError("", "Email ou mot de passe incorrect");
                return View(model);
            }

            await Connecter(utilisateur);

            // On n'accepte que les adresses de notre site (sécurité)
            if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
            {
                return Redirect(model.ReturnUrl);
            }
            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Home");
        }

        public IActionResult AccessDenied()
        {
            return View();
        }

        // ---------- Profil de l'utilisateur connecté ----------

        [Authorize]
        public IActionResult Profil()
        {
            int id = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var utilisateur = db.Utilisateurs.Find(id);
            if (utilisateur == null) return NotFound();

            // Pour un employé on charge aussi son rôle
            if (utilisateur is Employe employe)
            {
                db.Entry(employe).Reference(e => e.Role).Load();
            }
            return View(utilisateur);
        }

        // Crée le cookie de connexion avec les informations de l'utilisateur.
        // Le claim Role sert ensuite à [Authorize(Roles = "...")].
        private async Task Connecter(Utilisateur utilisateur)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, utilisateur.IdUtilisateur.ToString()),
                new Claim(ClaimTypes.Name, utilisateur.NomComplet),
                new Claim(ClaimTypes.Email, utilisateur.Email),
                new Claim(ClaimTypes.Role, AuthService.TypeDe(utilisateur))
            };

            var identite = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identite));
        }
    }
}
