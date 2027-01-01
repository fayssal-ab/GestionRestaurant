using GestionRestaurant.Models;

namespace GestionRestaurant.ViewModels
{
    // Données du partial _EtatVide (liste sans élément)
    public record EtatVide(string Icone, string Titre, string Texte, string? Lien = null, string? Action = null);

    // Libellés, couleurs et icônes des statuts, utilisés par le partial _Statut
    public static class Affichage
    {
        public static string Libelle(StatutReservation statut) => statut switch
        {
            StatutReservation.EnAttente => "En attente",
            StatutReservation.Confirmee => "Confirmée",
            StatutReservation.Annulee => "Annulée",
            _ => statut.ToString()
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
