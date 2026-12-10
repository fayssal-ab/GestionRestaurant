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

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ===== Partie 1 =====
            // Client, Serveur et Gerant sont rangés dans une seule table "Utilisateurs".
            // La colonne TypeUtilisateur dit de quel type est chaque ligne.
            modelBuilder.Entity<Utilisateur>()
                .HasDiscriminator<string>("TypeUtilisateur")
                .HasValue<Client>("Client")
                .HasValue<Serveur>("Serveur")
                .HasValue<Gerant>("Gerant");

            // Deux comptes ne peuvent pas avoir le même email
            modelBuilder.Entity<Utilisateur>()
                .HasIndex(u => u.Email)
                .IsUnique();

            // On interdit de supprimer un rôle tant que des employés l'utilisent
            modelBuilder.Entity<Employe>()
                .HasOne(e => e.Role)
                .WithMany(r => r.Employes)
                .HasForeignKey(e => e.RoleId)
                .OnDelete(DeleteBehavior.Restrict);

            // ===== Les autres parties ajoutent leur configuration ici =====
        }
    }
}
