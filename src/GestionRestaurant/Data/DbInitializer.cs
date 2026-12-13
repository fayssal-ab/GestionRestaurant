using GestionRestaurant.Models;
using GestionRestaurant.Services;
using Microsoft.EntityFrameworkCore;

namespace GestionRestaurant.Data
{

    public static class DbInitializer
    {
        public static void Initialiser(RestaurantContext db)
        {
            db.Database.Migrate();

            if (!db.Roles.Any())
            {
                db.Roles.Add(new Role { Nom = "Gérant", Description = "Dirige le restaurant et gère le personnel" });
                db.Roles.Add(new Role { Nom = "Serveur", Description = "Accueille les clients et prend les commandes" });
                db.SaveChanges();
            }

            if (!db.Gerants.Any())
            {
                var roleGerant = db.Roles.First(r => r.Nom == "Gérant");
                var gerant = new Gerant
                {
                    Nom = "Admin",
                    Prenom = "Gérant",
                    Email = "gerant@restaurant.ma",
                    Telephone = "0600000000",
                    DateEmbauche = DateTime.Today,
                    Salaire = 10000,
                    RoleId = roleGerant.IdRole
                };
                new AuthService(db).DefinirMotDePasse(gerant, "Gerant@123");
                db.Gerants.Add(gerant);
                db.SaveChanges();
            }
        }
    }
}
