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
        private readonly ActivationService activation;
        private readonly MotDePasseOublieService oubli;

        public AccountController(RestaurantContext context, AuthService authService, ActivationService activationService, MotDePasseOublieService oubliService)
        {
            db = context;
            auth = authService;
            activation = activationService;
            oubli = oubliService;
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

            // Le client doit activer son compte par email avant de se connecter
            if (await activation.EnvoyerLienAsync(client, LienActivation))
            {
                TempData["Succes"] = $"Compte créé. Ouvrez le lien envoyé à {client.Email} pour l'activer.";
                return RedirectToAction(nameof(Login));
            }
            TempData["Erreur"] = "Compte créé, mais l'email d'activation n'est pas parti. Demandez un nouveau lien.";
            return RedirectToAction(nameof(RenvoyerActivation));
        }

        // ---------- Activation du compte par email ----------

        // Page ouverte par le lien reçu par email
        public async Task<IActionResult> Activer(int id, string? jeton)
        {
            if (await activation.ActiverAsync(id, jeton))
            {
                TempData["Succes"] = "Votre compte est activé. Vous pouvez vous connecter.";
                return RedirectToAction(nameof(Login));
            }
            TempData["Erreur"] = "Ce lien n'est pas valable ou a expiré. Demandez un nouveau lien.";
            return RedirectToAction(nameof(RenvoyerActivation));
        }

        public IActionResult RenvoyerActivation()
        {
            return View(new RenvoyerActivationViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RenvoyerActivation(RenvoyerActivationViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            string email = AuthService.NormaliserEmail(model.Email);
            var utilisateur = db.Utilisateurs.FirstOrDefault(u => u.Email == email);
            if (utilisateur != null && ActivationService.PeutRenvoyer(utilisateur))
            {
                await activation.EnvoyerLienAsync(utilisateur, LienActivation);
            }

            // Même message dans tous les cas pour ne pas dire si l'email existe
            TempData["Succes"] = "Si un compte attend son activation avec cet email, un lien vient d'être envoyé. Attendez une minute avant d'en demander un autre.";
            return RedirectToAction(nameof(Login));
        }

        private string LienActivation(int id, string jeton)
        {
            return Url.Action(nameof(Activer), "Account", new { id, jeton }, Request.Scheme)!;
        }

        // ---------- Mot de passe oublié ----------

        public IActionResult MotDePasseOublie()
        {
            return View(new MotDePasseOublieViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MotDePasseOublie(MotDePasseOublieViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            await oubli.EnvoyerLienAsync(model.Email,
                jeton => Url.Action(nameof(NouveauMotDePasse), "Account", new { jeton }, Request.Scheme)!);

            // Même message dans tous les cas pour ne pas dire si l'email existe
            TempData["Succes"] = "Si un compte activé existe avec cet email, un lien vient d'être envoyé. Attendez une minute avant d'en demander un autre.";
            return RedirectToAction(nameof(Login));
        }

        // Page ouverte par le lien reçu par email
        public IActionResult NouveauMotDePasse(string? jeton)
        {
            if (oubli.Trouver(jeton) == null) return LienMotDePasseRefuse();
            return View(new NouveauMotDePasseViewModel { Jeton = jeton! });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult NouveauMotDePasse(NouveauMotDePasseViewModel model)
        {
            if (!ModelState.IsValid) return View(model);
            if (!oubli.Changer(model.Jeton, model.MotDePasse)) return LienMotDePasseRefuse();

            TempData["Succes"] = "Votre mot de passe est changé. Vous pouvez vous connecter.";
            return RedirectToAction(nameof(Login));
        }

        private IActionResult LienMotDePasseRefuse()
        {
            TempData["Erreur"] = "Ce lien n'est pas valable ou a expiré. Demandez un nouveau lien.";
            return RedirectToAction(nameof(MotDePasseOublie));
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

            if (!utilisateur.EmailConfirme)
            {
                ModelState.AddModelError("", "Votre compte n'est pas encore activé. Ouvrez le lien reçu par email.");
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
