using System.Net;
using System.Security.Cryptography;
using System.Text;
using GestionRestaurant.Data;
using GestionRestaurant.Models;

namespace GestionRestaurant.Services
{
    // Activation d'un compte par un lien envoyé par email
    public class ActivationService
    {
        private static readonly TimeSpan DureeJeton = TimeSpan.FromHours(24);
        private static readonly TimeSpan DelaiEntreEnvois = TimeSpan.FromMinutes(1);

        private readonly RestaurantContext db;
        private readonly IEmailService email;
        private readonly ILogger<ActivationService> logger;

        public ActivationService(RestaurantContext context, IEmailService emailService, ILogger<ActivationService> logger)
        {
            db = context;
            email = emailService;
            this.logger = logger;
        }

        // Crée un nouveau jeton et envoie le lien. Le lien précédent ne marche plus.
        // "creerLien" reçoit l'id et le jeton, et retourne l'adresse complète de la page d'activation.
        // Retourne false si l'email n'est pas parti.
        public async Task<bool> EnvoyerLienAsync(Utilisateur utilisateur, Func<int, string, string> creerLien)
        {
            string jeton = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
            utilisateur.JetonActivation = Hacher(jeton);
            utilisateur.JetonExpiration = DateTime.UtcNow.Add(DureeJeton);
            await db.SaveChangesAsync();

            string lien = WebUtility.HtmlEncode(creerLien(utilisateur.IdUtilisateur, jeton));
            string contenu =
                $"<p>Bonjour {WebUtility.HtmlEncode(utilisateur.Prenom)},</p>" +
                "<p>Cliquez sur ce lien pour activer votre compte :</p>" +
                $"<p><a href=\"{lien}\">{lien}</a></p>" +
                "<p>Le lien est valable 24 heures.</p>";

            try
            {
                await email.EnvoyerAsync(utilisateur.Email, "Activez votre compte", contenu);
                return true;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "L'email d'activation du compte {Id} n'est pas parti", utilisateur.IdUtilisateur);

                // On efface le jeton pour permettre un nouvel envoi tout de suite
                utilisateur.JetonActivation = null;
                utilisateur.JetonExpiration = null;
                await db.SaveChangesAsync();
                return false;
            }
        }

        // Évite d'envoyer plusieurs emails à la suite à la même personne
        public static bool PeutRenvoyer(Utilisateur utilisateur)
        {
            return !utilisateur.EmailConfirme
                && (utilisateur.JetonExpiration == null
                    || utilisateur.JetonExpiration < DateTime.UtcNow + DureeJeton - DelaiEntreEnvois);
        }

        public async Task<bool> ActiverAsync(int id, string? jeton)
        {
            var utilisateur = await db.Utilisateurs.FindAsync(id);
            if (utilisateur == null || string.IsNullOrEmpty(jeton)) return false;
            if (utilisateur.JetonActivation != Hacher(jeton)) return false;
            if (utilisateur.EmailConfirme) return true; // lien ouvert deux fois
            if (utilisateur.JetonExpiration < DateTime.UtcNow) return false;

            utilisateur.EmailConfirme = true;
            await db.SaveChangesAsync();
            return true;
        }

        // Comme le mot de passe, le jeton n'est pas gardé en clair dans la base
        private static string Hacher(string jeton)
        {
            return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(jeton)));
        }
    }
}
