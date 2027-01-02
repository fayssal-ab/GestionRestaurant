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
                    EmailConfirme = true, // le premier gérant n'a pas besoin d'activation
                    RoleId = roleGerant.IdRole
                };
                new AuthService(db).DefinirMotDePasse(gerant, "Gerant@123");
                db.Gerants.Add(gerant);
                db.SaveChanges();
            }

            if (!db.Plats.Any())
            {
                db.Plats.AddRange(
                    new Plat { Nom = "Salade Marocaine", Description = "Tomates, concombres, oignons, olives et vinaigrette citronnée", Prix = 35, Disponibilite = true },
                    new Plat { Nom = "Tajine Poulet Citron", Description = "Poulet fermier mijoté aux citrons confits et olives vertes", Prix = 85, Disponibilite = true },
                    new Plat { Nom = "Couscous Royal", Description = "Semoule fine, légumes de saison, poulet, merguez et agneau", Prix = 110, Disponibilite = true },
                    new Plat { Nom = "Pastilla au Poulet", Description = "Feuilleté croustillant au poulet, amandes et cannelle", Prix = 95, Disponibilite = true },
                    new Plat { Nom = "Burger Maison", Description = "Steak haché frais, cheddar affiné, sauce maison et frites", Prix = 75, Disponibilite = true },
                    new Plat { Nom = "Jus d'Orange Frais", Description = "Oranges pressées minute", Prix = 20, Disponibilite = true },
                    new Plat { Nom = "Thé à la Menthe", Description = "Thé vert traditionnel à la menthe fraîche", Prix = 15, Disponibilite = true }
                );
                db.SaveChanges();
            }
        }
    }
}
