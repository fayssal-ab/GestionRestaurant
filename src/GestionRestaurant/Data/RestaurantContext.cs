
using GestionRestaurant.Models;
using Microsoft.EntityFrameworkCore;

namespace GestionRestaurant.Data
{
    public class RestaurantContext : DbContext
    {
        public RestaurantContext(DbContextOptions<RestaurantContext> options) : base(options)
        {
        }

        // ===== Partie 1 : Authentification et employés =====
        public DbSet<Utilisateur> Utilisateurs { get; set; }
        public DbSet<Client> Clients { get; set; }
        public DbSet<Employe> Employes { get; set; }
        public DbSet<Serveur> Serveurs { get; set; }
        public DbSet<Gerant> Gerants { get; set; }
        public DbSet<Role> Roles { get; set; }

        // ===== Partie 2 : Réservations et tables =====
        public DbSet<Reservation> Reservations { get; set; }
        public DbSet<TableRestaurant> TablesRestaurant { get; set; }

        // ===== Partie 3 (minimal pour Commandes) : Menu =====
        public DbSet<Plat> Plats { get; set; }

        // ===== Partie 4 : Commandes =====
        public DbSet<Commande> Commandes { get; set; }
        public DbSet<LigneCommande> LignesCommande { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ===== Partie 1 =====
            modelBuilder.Entity<Utilisateur>()
                .HasDiscriminator<string>("TypeUtilisateur")
                .HasValue<Client>("Client")
                .HasValue<Serveur>("Serveur")
                .HasValue<Gerant>("Gerant");

            modelBuilder.Entity<Utilisateur>()
                .HasIndex(u => u.Email)
                .IsUnique();

            modelBuilder.Entity<Employe>()
                .HasOne(e => e.Role)
                .WithMany(r => r.Employes)
                .HasForeignKey(e => e.RoleId)
                .OnDelete(DeleteBehavior.Restrict);

            // ===== Partie 2 =====
            // Un client peut effectuer plusieurs réservations
            modelBuilder.Entity<Reservation>()
                .HasOne(r => r.Client)
                .WithMany()
                .HasForeignKey(r => r.ClientId)
                .OnDelete(DeleteBehavior.Restrict);

            // Une table peut avoir plusieurs réservations
            modelBuilder.Entity<Reservation>()
                .HasOne(r => r.TableRestaurant)
                .WithMany(t => t.Reservations)
                .HasForeignKey(r => r.TableRestaurantId)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Reservation>()
                .Property(r => r.Statut)
                 .HasConversion<string>();

            // ===== Partie 4 : Commandes =====
            modelBuilder.Entity<Commande>()
                .Property(c => c.Statut)
                .HasConversion<string>();

            modelBuilder.Entity<Commande>()
                .Property(c => c.ModeCommande)
                .HasConversion<string>();

            // Un client passe plusieurs commandes
            modelBuilder.Entity<Commande>()
                .HasOne(c => c.Client)
                .WithMany()
                .HasForeignKey(c => c.ClientId)
                .OnDelete(DeleteBehavior.Restrict);

            // Un serveur prend optionnellement plusieurs commandes
            modelBuilder.Entity<Commande>()
                .HasOne(c => c.Serveur)
                .WithMany(s => s.Commandes)
                .HasForeignKey(c => c.ServeurId)
                .OnDelete(DeleteBehavior.Restrict);

            // Une commande sur place concerne optionnellement une table
            modelBuilder.Entity<Commande>()
                .HasOne(c => c.TableRestaurant)
                .WithMany()
                .HasForeignKey(c => c.TableRestaurantId)
                .OnDelete(DeleteBehavior.Restrict);

            // Une commande contient 1..* lignes de commande
            modelBuilder.Entity<LigneCommande>()
                .HasOne(l => l.Commande)
                .WithMany(c => c.Lignes)
                .HasForeignKey(l => l.CommandeId)
                .OnDelete(DeleteBehavior.Cascade);

            // Chaque ligne de commande concerne un plat
            modelBuilder.Entity<LigneCommande>()
                .HasOne(l => l.Plat)
                .WithMany()
                .HasForeignKey(l => l.PlatId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
