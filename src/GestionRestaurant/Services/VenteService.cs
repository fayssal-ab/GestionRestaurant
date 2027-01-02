using GestionRestaurant.Data;
using GestionRestaurant.Models;
using Microsoft.EntityFrameworkCore;

namespace GestionRestaurant.Services
{
    // Enregistre les ventes et calcule les factures
    public class VenteService
    {
        // TVA de la restauration : 10 %. Les prix du menu sont TTC.
        public const double TauxTva = 0.10;

        private readonly RestaurantContext db;

        public VenteService(RestaurantContext context)
        {
            db = context;
        }

        // Les commandes servies qui ne sont pas encore payées
        public IQueryable<Commande> CommandesAEncaisser()
        {
            return db.Commandes.Where(c => c.Statut == StatutCommande.Servie && c.Vente == null);
        }

        public static Facture CalculerFacture(double total, double remise)
        {
            double ttc = Math.Round(total * (1 - remise / 100), 2);
            return new Facture
            {
                DateFacture = DateTime.Now,
                Remise = remise,
                MontantTTC = ttc,
                MontantHT = Math.Round(ttc / (1 + TauxTva), 2)
            };
        }

        // Crée la vente et sa facture en même temps
        public async Task<(Vente? Vente, string? Erreur)> EnregistrerAsync(int commandeId, double remise)
        {
            if (!(remise >= 0 && remise <= 100))
            {
                return (null, "La remise doit être entre 0 et 100 %.");
            }

            var commande = await db.Commandes
                .Include(c => c.Vente)
                .FirstOrDefaultAsync(c => c.IdCommande == commandeId);

            if (commande == null) return (null, "Commande introuvable.");
            if (commande.Vente != null) return (null, "Cette commande est déjà payée.");
            if (commande.Statut != StatutCommande.Servie)
            {
                return (null, "La commande doit être servie avant d'enregistrer la vente.");
            }

            var vente = new Vente
            {
                DateVente = DateTime.Now,
                MontantTotal = commande.Total,
                CommandeId = commande.IdCommande,
                Facture = CalculerFacture(commande.Total, remise)
            };
            db.Ventes.Add(vente);
            await db.SaveChangesAsync();
            return (vente, null);
        }
    }
}
