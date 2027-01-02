using System.Net;
using System.Security.Cryptography;
using System.Text;
using GestionRestaurant.Data;
using GestionRestaurant.Models;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.Extensions.Caching.Memory;

namespace GestionRestaurant.Services
{
    // Mot de passe oublié : envoie un lien par email, puis enregistre le nouveau mot de passe.
    // Le jeton du lien est chiffré et contient sa date de fin : rien n'est ajouté dans la base.
    public class MotDePasseOublieService
    {
        private static readonly TimeSpan DureeJeton = TimeSpan.FromHours(2);
        private static readonly TimeSpan DelaiEntreEnvois = TimeSpan.FromMinutes(1);

        private readonly RestaurantContext db;
        private readonly AuthService auth;
        private readonly IEmailService email;
        private readonly IMemoryCache cache;
        private readonly ITimeLimitedDataProtector protecteur;
        private readonly ILogger<MotDePasseOublieService> logger;

        public MotDePasseOublieService(RestaurantContext context, AuthService authService, IEmailService emailService,
            IMemoryCache memoryCache, IDataProtectionProvider protection, ILogger<MotDePasseOublieService> logger)
        {
            db = context;
            auth = authService;
            email = emailService;
            cache = memoryCache;
            protecteur = protection.CreateProtector("MotDePasseOublie").ToTimeLimitedDataProtector();
            this.logger = logger;
        }

        // N'envoie rien si le compte n'existe pas ou n'est pas activé.
        // La page affiche le même message dans tous les cas.
        public async Task EnvoyerLienAsync(string adresse, Func<string, string> creerLien)
        {
            string e = AuthService.NormaliserEmail(adresse);
            var utilisateur = db.Utilisateurs.FirstOrDefault(u => u.Email == e);
            if (utilisateur == null || !utilisateur.EmailConfirme) return;

            // Évite d'envoyer plusieurs emails à la suite à la même personne
            string cle = $"mot-de-passe-oublie-{utilisateur.IdUtilisateur}";
            if (cache.TryGetValue(cle, out _)) return;
            cache.Set(cle, true, DelaiEntreEnvois);

            string lien = WebUtility.HtmlEncode(creerLien(CreerJeton(utilisateur, DureeJeton)));
            string contenu =
                $"<p>Bonjour {WebUtility.HtmlEncode(utilisateur.Prenom)},</p>" +
                "<p>Cliquez sur ce lien pour choisir un nouveau mot de passe :</p>" +
                $"<p><a href=\"{lien}\">{lien}</a></p>" +
                "<p>Le lien est valable 2 heures. Si vous n'avez rien demandé, ignorez cet email.</p>";

            try
            {
                await email.EnvoyerAsync(utilisateur.Email, "Réinitialisation du mot de passe", contenu);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "L'email de réinitialisation du compte {Id} n'est pas parti", utilisateur.IdUtilisateur);
                cache.Remove(cle); // permet de réessayer tout de suite
            }
        }

        public string CreerJeton(Utilisateur utilisateur, TimeSpan duree)
        {
            return protecteur.Protect($"{utilisateur.IdUtilisateur}:{Empreinte(utilisateur)}", duree);
        }

        // Retourne le compte du lien, ou null si le lien est faux, expiré ou déjà utilisé
        public Utilisateur? Trouver(string? jeton)
        {
            if (string.IsNullOrEmpty(jeton)) return null;
            try
            {
                var parties = protecteur.Unprotect(jeton).Split(':');
                var utilisateur = db.Utilisateurs.Find(int.Parse(parties[0]));
                return utilisateur != null && Empreinte(utilisateur) == parties[1] ? utilisateur : null;
            }
            catch (CryptographicException)
            {
                return null;
            }
        }

        public bool Changer(string? jeton, string nouveauMotDePasse)
        {
            var utilisateur = Trouver(jeton);
            if (utilisateur == null) return false;

            auth.DefinirMotDePasse(utilisateur, nouveauMotDePasse);
            db.SaveChanges();
            return true;
        }

        // Change avec le mot de passe : un lien ne sert donc qu'une seule fois
        private static string Empreinte(Utilisateur utilisateur)
        {
            return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(utilisateur.MotDePasse)));
        }
    }
}
