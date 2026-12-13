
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
        }
    }
}
