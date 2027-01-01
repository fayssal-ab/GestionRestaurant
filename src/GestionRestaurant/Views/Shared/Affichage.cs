using System.Text.RegularExpressions;
using GestionRestaurant.Models;

namespace GestionRestaurant.ViewModels
{
    // Données du partial _EtatVide (liste sans élément)
    public record EtatVide(string Icone, string Titre, string Texte, string? Lien = null, string? Action = null);

    // Libellés, couleurs et icônes des statuts, utilisés par le partial _Statut
    public static class Affichage
    {
        // Illustration d'un plat d'après son nom : photo de img/accueil, sinon un dessin de la police Counterscraps.
        // "y" est un saladier, utilisé pour un plat que l'on ne reconnaît pas.
        private static readonly (string Mot, string Photo)[] Photos =
        {
            ("salade", "salade"), ("tajine", "tajine"), ("couscous", "couscous"), ("pastilla", "pastilla"),
            ("burger", "burger"), ("jus", "jus"), ("th[ée]", "the")
        };

        public static string? Photo(string? nom) => Photos
            .FirstOrDefault(p => Regex.IsMatch(nom ?? "", $@"\b{p.Mot}", RegexOptions.IgnoreCase)).Photo;

        public const string DessinParDefaut = "y";

        public static string Libelle(StatutReservation statut) => statut switch
        {
            StatutReservation.EnAttente => "En attente",
            StatutReservation.Confirmee => "Confirmée",
            StatutReservation.Annulee => "Annulée",
            _ => statut.ToString()
        };

        public static string Libelle(StatutTache statut) => statut switch
        {
            StatutTache.AFaire => "À faire",
            StatutTache.EnCours => "En cours",
            StatutTache.Terminee => "Terminée",
            _ => statut.ToString()
        };

        public static (string Classe, string Icone) Style(StatutTache statut) => statut switch
        {
            StatutTache.EnCours => ("statut-ambre", "bi-hourglass-split"),
            StatutTache.Terminee => ("statut-vert", "bi-check-lg"),
            _ => ("statut-neutre", "bi-clock")
        };

        public static (string Classe, string Icone) Style(StatutReservation statut) => statut switch
        {
            StatutReservation.Confirmee => ("statut-vert", "bi-check-lg"),
            StatutReservation.Annulee => ("statut-rouge", "bi-x-lg"),
            _ => ("statut-neutre", "bi-clock")
        };

        public static (string Classe, string Icone) Style(StatutCommande statut) => statut switch
        {
            StatutCommande.Validee => ("statut-bleu", "bi-check-lg"),
            StatutCommande.EnPreparation => ("statut-ambre", "bi-fire"),
            StatutCommande.Prete => ("statut-plein", "bi-bell"),
            StatutCommande.Servie => ("statut-vert", "bi-check2-all"),
            StatutCommande.Annulee => ("statut-rouge", "bi-x-lg"),
            _ => ("statut-neutre", "bi-clock")
        };
    }
}
