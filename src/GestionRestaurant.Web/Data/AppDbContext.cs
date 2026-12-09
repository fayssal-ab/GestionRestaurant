using GestionRestaurant.Web.Models.Auth;
using GestionRestaurant.Web.Models.Commandes;
using GestionRestaurant.Web.Models.Menu;
using GestionRestaurant.Web.Models.Reservations;
using GestionRestaurant.Web.Models.Ventes;
using Microsoft.EntityFrameworkCore;

namespace GestionRestaurant.Web.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    // Personne 1 — Auth & employés
    public DbSet<Utilisateur> Utilisateurs => Set<Utilisateur>();
    public DbSet<Client> Clients => Set<Client>();
    public DbSet<Employe> Employes => Set<Employe>();
    public DbSet<Serveur> Serveurs => Set<Serveur>();
    public DbSet<Gerant> Gerants => Set<Gerant>();
    public DbSet<Role> Roles => Set<Role>();

    // Personne 2 — Réservations & tables
    public DbSet<Reservation> Reservations => Set<Reservation>();
    public DbSet<TableRestaurant> Tables => Set<TableRestaurant>();

    // Personne 3 — Menu & stock
    public DbSet<Plat> Plats => Set<Plat>();
    public DbSet<Ingredient> Ingredients => Set<Ingredient>();
    public DbSet<Composition> Compositions => Set<Composition>();

    // Personne 4 — Commandes
    public DbSet<Commande> Commandes => Set<Commande>();
    public DbSet<LigneCommande> LignesCommande => Set<LigneCommande>();

    // Personne 5 — Ventes & planning
    public DbSet<Vente> Ventes => Set<Vente>();
    public DbSet<Facture> Factures => Set<Facture>();
    public DbSet<Horaire> Horaires => Set<Horaire>();
    public DbSet<Tache> Taches => Set<Tache>();

    protected override void OnModelCreating(ModelBuilder mb)
    {
        base.OnModelCreating(mb);

        // ---------- Personne 1 ----------
        mb.Entity<Utilisateur>().HasKey(u => u.IdUtilisateur);
        mb.Entity<Utilisateur>().HasIndex(u => u.Email).IsUnique();
        mb.Entity<Utilisateur>()
            .HasDiscriminator<string>("TypeUtilisateur")
            .HasValue<Client>("Client")
            .HasValue<Serveur>("Serveur")
            .HasValue<Gerant>("Gerant");
        mb.Entity<Role>().HasKey(r => r.IdRole);
        mb.Entity<Employe>()
            .HasOne(e => e.Role).WithMany(r => r.Employes)
            .HasForeignKey(e => e.RoleId).OnDelete(DeleteBehavior.Restrict);

        // ---------- Personne 2 ----------
        mb.Entity<TableRestaurant>().HasKey(t => t.IdTable);
        mb.Entity<TableRestaurant>().HasIndex(t => t.Numero).IsUnique();
        mb.Entity<Reservation>().HasKey(r => r.IdReservation);
        mb.Entity<Reservation>()
            .HasOne(r => r.Client).WithMany(c => c.Reservations)
            .HasForeignKey(r => r.ClientId);
        mb.Entity<Reservation>()
            .HasOne(r => r.Table).WithMany(t => t.Reservations)
            .HasForeignKey(r => r.TableRestaurantId);

        // ---------- Personne 3 ----------
        mb.Entity<Plat>().HasKey(p => p.IdPlat);
        mb.Entity<Ingredient>().HasKey(i => i.IdIngredient);
        mb.Entity<Composition>().HasKey(c => new { c.PlatId, c.IngredientId });
        mb.Entity<Composition>()
            .HasOne(c => c.Plat).WithMany(p => p.Compositions).HasForeignKey(c => c.PlatId);
        mb.Entity<Composition>()
            .HasOne(c => c.Ingredient).WithMany(i => i.Compositions).HasForeignKey(c => c.IngredientId);

        // ---------- Personne 4 ----------
        mb.Entity<Commande>().HasKey(c => c.IdCommande);
        mb.Entity<Commande>().Property(c => c.ModeCommande).HasConversion<string>();
        mb.Entity<Commande>()
            .HasOne(c => c.Client).WithMany(cl => cl.Commandes)
            .HasForeignKey(c => c.ClientId).OnDelete(DeleteBehavior.Restrict);
        mb.Entity<Commande>()
            .HasOne(c => c.Serveur).WithMany(s => s.Commandes)
            .HasForeignKey(c => c.ServeurId).OnDelete(DeleteBehavior.SetNull);
        mb.Entity<Commande>()
            .HasOne(c => c.Table).WithMany(t => t.Commandes)
            .HasForeignKey(c => c.TableRestaurantId).OnDelete(DeleteBehavior.SetNull);
        mb.Entity<LigneCommande>().HasKey(l => l.IdLigneCommande);
        mb.Entity<LigneCommande>()
            .HasOne(l => l.Commande).WithMany(c => c.Lignes)
            .HasForeignKey(l => l.CommandeId).OnDelete(DeleteBehavior.Cascade);
        mb.Entity<LigneCommande>()
            .HasOne(l => l.Plat).WithMany(p => p.LignesCommande)
            .HasForeignKey(l => l.PlatId).OnDelete(DeleteBehavior.Restrict);

        // ---------- Personne 5 ----------
        mb.Entity<Vente>().HasKey(v => v.IdVente);
        mb.Entity<Vente>()
            .HasOne(v => v.Commande).WithOne(c => c.Vente)
            .HasForeignKey<Vente>(v => v.CommandeId);
        mb.Entity<Facture>().HasKey(f => f.IdFacture);
        mb.Entity<Facture>()
            .HasOne(f => f.Vente).WithOne(v => v.Facture)
            .HasForeignKey<Facture>(f => f.VenteId).OnDelete(DeleteBehavior.Cascade);
        mb.Entity<Horaire>().HasKey(h => h.IdHoraire);
        mb.Entity<Horaire>()
            .HasOne(h => h.Employe).WithMany(e => e.Horaires).HasForeignKey(h => h.EmployeId);
        mb.Entity<Tache>().HasKey(t => t.IdTache);
        mb.Entity<Tache>()
            .HasOne(t => t.Employe).WithMany(e => e.Taches).HasForeignKey(t => t.EmployeId);
    }
}
