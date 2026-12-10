using GestionRestaurant.Data;
using GestionRestaurant.Models;
using Microsoft.AspNetCore.Identity;

namespace GestionRestaurant.Services
{
    // Toute la logique des comptes : mots de passe, vérification de l'email, connexion.
    public class AuthService
    {
        private readonly RestaurantContext db;
        private readonly PasswordHasher<Utilisateur> hasher = new();

        public AuthService(RestaurantContext context)
        {
            db = context;
        }

        // On compare les emails sans espaces et en minuscules
        public static string NormaliserEmail(string email)
        {
            return email.Trim().ToLower();
        }

        // Vrai si un autre compte utilise déjà cet email.
        // "sauf" sert pendant la modification : on ignore le compte modifié lui-même.
        public bool EmailExiste(string email, int? sauf = null)
        {
            string e = NormaliserEmail(email);
            return db.Utilisateurs.Any(u => u.Email == e && u.IdUtilisateur != sauf);
        }

        // Remplace le mot de passe par son hash avant l'enregistrement
        public void DefinirMotDePasse(Utilisateur utilisateur, string motDePasse)
        {
            utilisateur.MotDePasse = hasher.HashPassword(utilisateur, motDePasse);
        }

        // Retourne l'utilisateur si l'email et le mot de passe sont bons, sinon null
        public Utilisateur? Verifier(string email, string motDePasse)
        {
            string e = NormaliserEmail(email);
            var utilisateur = db.Utilisateurs.FirstOrDefault(u => u.Email == e);
            if (utilisateur == null) return null;

            var resultat = hasher.VerifyHashedPassword(utilisateur, utilisateur.MotDePasse, motDePasse);
            if (resultat == PasswordVerificationResult.Failed) return null;

            return utilisateur;
        }

        // Le type du compte sert de rôle pour les droits d'accès : [Authorize(Roles = "Gerant")]
        public static string TypeDe(Utilisateur utilisateur)
        {
            if (utilisateur is Gerant) return "Gerant";
            if (utilisateur is Serveur) return "Serveur";
            return "Client";
        }
    }
}
