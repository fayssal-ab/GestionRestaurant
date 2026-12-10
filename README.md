# Gestion d'un Restaurant

Projet .NET : **ASP.NET Core MVC (.NET 8) + Entity Framework Core + SQL Server**.

**Objectif :** assurer une gestion efficace pour offrir une expérience culinaire de qualité tout en maintenant la rentabilité du restaurant.

## Équipe

Fayssal Abaibat · Walid Anadif · Aymane Rabi · Ismail El Idrissi · Ilyass El Harrak

## Fonctionnalités demandées

**Gestion des commandes**
- Prise des commandes des clients via une interface intuitive
- Gestion des réservations de tables et des commandes à emporter
- Personnalisation des commandes selon les préférences des clients

**Gestion des stocks**
- Enregistrement des ingrédients et produits utilisés pour les plats du menu
- Suivi des niveaux de stock pour éviter les ruptures

**Gestion des ventes**
- Enregistrement des ventes avec le détail des plats vendus
- Génération de factures pour chaque transaction
- Application de remises ou de promotions

**Gestion du personnel**
- Enregistrement des informations des employés
- Gestion des horaires, des tâches et des rôles

## Diagrammes

### Diagramme de cas d'utilisation

![Diagramme de cas d'utilisation](docs/diagramme-cas-utilisation.jpg)

### Diagramme de classes

![Diagramme de classes](docs/diagramme-classes.jpg)

## Tâches de chaque personne

Chacun fait sa partie complète : **base de données, backend, interface et tests**.

### Personne 1 — Authentification et employés
**Responsable :** à définir · **Branche :** `feature/auth`
**Classes :** Utilisateur, Client, Employe, Serveur, Gerant, Role

- [x] Inscription et connexion
- [x] Droits selon le rôle (Client, Serveur, Gérant)
- [x] Gestion des informations des employés
- [x] Gestion des rôles
- [x] Base de données · Backend · Interface · Tests

### Personne 2 — Réservations et tables
**Responsable :** à définir · **Branche :** `feature/reservations`
**Classes :** Reservation, TableRestaurant

- [ ] Gestion des tables
- [ ] Réserver une table et annuler une réservation
- [ ] Vérifier la disponibilité et la capacité
- [ ] Espace client
- [ ] Base de données · Backend · Interface · Tests

### Personne 3 — Menu et stock
**Responsable :** à définir · **Branche :** `feature/menu`
**Classes :** Plat, Ingredient, Composition

- [ ] Gestion du menu
- [ ] Gestion des ingrédients
- [ ] Suivi des niveaux de stock et alerte seuil minimum
- [ ] Diminuer le stock quand une commande est validée
- [ ] Base de données · Backend · Interface · Tests

### Personne 4 — Commandes
**Responsable :** à définir · **Branche :** `feature/commandes`
**Classes :** Commande, LigneCommande, ModeCommande

- [ ] Passer une commande
- [ ] Choisir le mode : sur place / à emporter
- [ ] Personnaliser la commande
- [ ] Calcul du total et suivi du statut
- [ ] Base de données · Backend · Interface · Tests

### Personne 5 — Ventes et planning
**Responsable :** à définir · **Branche :** `feature/ventes`
**Classes :** Vente, Facture, Horaire, Tache

- [ ] Enregistrer les ventes
- [ ] Générer la facture et appliquer une remise
- [ ] Consulter les ventes
- [ ] Gestion des horaires
- [ ] Gestion des tâches
- [ ] Base de données · Backend · Interface · Tests

## Lancer le projet

Prérequis : [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) et SQL Server.

1. Vérifier la chaîne de connexion `RestaurantDb` dans `src/GestionRestaurant/appsettings.json`.
   Par défaut elle utilise **LocalDB** (installé avec Visual Studio sur Windows).
   Avec SQL Server dans Docker, remplacez-la par :
   `Server=localhost,1433;Database=GestionRestaurant;User Id=sa;Password=VOTRE_MOT_DE_PASSE;TrustServerCertificate=True`
2. Lancer :

```bash
dotnet run --project src/GestionRestaurant   # crée la base automatiquement
dotnet test                                  # lance les tests
```

Un gérant est créé au premier lancement : **gerant@restaurant.ma** / **Gerant@123**.

### Structure

```
src/GestionRestaurant/
  Models/        Les classes du diagramme
  Data/          RestaurantContext (la base) et DbInitializer (premier gérant)
  Services/      Logique métier (AuthService pour les comptes)
  ViewModels/    Les formulaires
  Controllers/   Les contrôleurs
  Views/         Les pages
  Migrations/    Historique de la base
tests/GestionRestaurant.Tests/   Tests xUnit (base en mémoire : TestDb.Creer())
```

### Ajouter vos tables

1. Créer vos classes dans `Models/` et ajouter vos `DbSet` dans `Data/RestaurantContext.cs` (dans votre section).
2. Créer la migration :

```bash
dotnet tool restore
cd src/GestionRestaurant
dotnet tool run dotnet-ef migrations add NomDeVotrePartie
```

3. Pour protéger une page : `[Authorize(Roles = "Gerant")]`, `[Authorize(Roles = "Serveur,Gerant")]` ou `[Authorize]` (tout utilisateur connecté).

## Règles Git

1. Ne jamais pousser directement sur `main`.
2. Chacun travaille sur sa branche : `feature/auth`, `feature/reservations`, `feature/menu`, `feature/commandes`, `feature/ventes`.
3. Avant d'ouvrir une Pull Request : `git pull origin main`, puis vérifier que le projet compile.

```bash
git checkout -b feature/menu
# ... travail ...
git add .
git commit -m "Menu: CRUD des plats"
git push -u origin feature/menu
# puis ouvrir une Pull Request sur GitHub
```
