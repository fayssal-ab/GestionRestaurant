namespace GestionRestaurant.Web.Models.Auth;

// Personne 1 — Authentification et employés
public abstract class Utilisateur
{
    public int IdUtilisateur { get; set; }
    public string Nom { get; set; } = string.Empty;
    public string Prenom { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Telephone { get; set; } = string.Empty;
    public string MotDePasse { get; set; } = string.Empty; // à stocker hashé
}
