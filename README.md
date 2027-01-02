# Gestion d'un Restaurant

Projet .NET : **ASP.NET Core MVC (.NET 8) + Entity Framework Core + SQL Server**.

**Objectif :** assurer une gestion efficace pour offrir une expérience culinaire de qualité tout en maintenant la rentabilité du restaurant.

## Aperçu

![Accueil du site](docs/captures/accueil-visiteur.webp)

| Espace client | La carte |
| --- | --- |
| ![Espace client avec le suivi de commande](docs/captures/espace-client.webp) | ![Carte des plats en photos](docs/captures/carte.webp) |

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

<table>
  <tr>
    <th>Cas d'utilisation</th>
    <th>Classes</th>
  </tr>
  <tr>
    <td align="center"><a href="docs/diagramme-cas-utilisation.jpg"><img src="docs/diagramme-cas-utilisation.jpg" width="420" alt="Diagramme de cas d'utilisation"></a></td>
    <td align="center"><a href="docs/diagramme-classes.jpg"><img src="docs/diagramme-classes.jpg" width="260" alt="Diagramme de classes"></a></td>
  </tr>
</table>

Cliquez sur un diagramme pour l'ouvrir en grand.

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

- [x] Passer une commande
- [x] Choisir le mode : sur place / à emporter
- [x] Personnaliser la commande
- [x] Calcul du total et suivi du statut
- [x] Base de données · Backend · Interface · Tests

Détails de l'implémentation : [docs/README-commandes.md](docs/README-commandes.md).

### Personne 5 — Ventes et planning
**Responsable :** à définir · **Branche :** `feature/ventes`
**Classes :** Vente, Facture, Horaire, Tache

- [x] Enregistrer les ventes
- [x] Générer la facture et appliquer une remise
- [x] Consulter les ventes
- [x] Gestion des horaires
- [x] Gestion des tâches
- [x] Base de données · Backend · Interface · Tests

## Lancer le projet

### Avec Visual Studio (Windows)

Fonctionne avec **Visual Studio 2022** (version 17.8 ou plus) et **Visual Studio 2026**.

1. Dans Visual Studio Installer, cocher la charge de travail **« Développement web et ASP.NET »** (elle installe aussi SQL Server LocalDB).
2. Avoir le **.NET 8 SDK** : [télécharger ici](https://dotnet.microsoft.com/download/dotnet/8.0).
   Avec Visual Studio 2026, installez-le aussi si vous voyez l'erreur « framework 'Microsoft.NETCore.App', version '8.0.0' was not found ».
3. Fichier > Cloner un dépôt > coller l'URL du repo, puis ouvrir `GestionRestaurant.sln`.
4. Appuyer sur **F5** : la base `GestionRestaurant` est créée automatiquement dans LocalDB.
5. Tests : menu Test > Exécuter tous les tests.

Pour créer une migration après avoir ajouté vos classes :
Outils > Gestionnaire de package NuGet > Console du gestionnaire de package, choisir le projet `GestionRestaurant`, puis :

```
Add-Migration NomDeVotrePartie
```

(Pas besoin de `Update-Database` : l'application applique les migrations au démarrage.)

### En ligne de commande (Linux / macOS / Windows)

Prérequis : [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) et SQL Server.

La chaîne de connexion `RestaurantDb` est dans `src/GestionRestaurant/appsettings.json`.
Par défaut elle utilise **LocalDB** (Windows). Avec SQL Server dans Docker, remplacez-la par :
`Server=localhost,1433;Database=GestionRestaurant;User Id=sa;Password=VOTRE_MOT_DE_PASSE;TrustServerCertificate=True`

```bash
dotnet run --project src/GestionRestaurant   # crée la base automatiquement
dotnet test                                  # lance les tests
```

### Comptes pour tester

Au premier lancement, la base contient les plats et un seul compte, le gérant : **gerant@restaurant.ma** / **Gerant@123**.
Chacun a sa propre base, il faut donc créer le reste une fois sur son poste :

1. Se connecter avec le gérant.
2. **Tables** > Ajouter une table (2 ou 3). Sans table, on ne peut ni réserver ni commander sur place.
3. **Employés** > Ajouter un employé, type **Serveur**, par exemple `serveur@restaurant.ma`.
4. Se déconnecter, puis **Créer un compte** : tout compte créé ici est un compte client.
5. Activer chaque nouveau compte avec le lien affiché dans la console (voir « Activation du compte par email » plus bas).

Pour voir le suivi de commande, ouvrir deux navigateurs : le client passe une commande, le serveur change son statut, et l'accueil du client se met à jour en 20 secondes au plus.

| Rôle | Accès |
| --- | --- |
| Client | Commander, réserver, suivre ses commandes et ses réservations |
| Serveur | Commandes, réservations, encaissement, son planning |
| Gérant | Commandes, ventes, tables, employés, rôles, horaires, tâches |

### Activation du compte par email

Après l'inscription (ou l'ajout d'un employé par le gérant), le compte reçoit un lien par email. La connexion est refusée tant que le lien n'est pas ouvert. Le lien est valable 24 heures.

Le lien « Mot de passe oublié ? » de la page de connexion envoie aussi un lien par email, valable 2 heures et utilisable une seule fois. Il marche pour les comptes déjà activés.

Sans configuration, en développement, l'email n'est pas envoyé : il s'affiche dans la **console** de l'application, avec le lien à ouvrir.

Pour envoyer de vrais emails avec Gmail, créez un [mot de passe d'application](https://myaccount.google.com/apppasswords) (la validation en deux étapes doit être activée), puis :

```bash
cd src/GestionRestaurant
dotnet user-secrets set "Email:Utilisateur" "votre.adresse@gmail.com"
dotnet user-secrets set "Email:MotDePasse" "le mot de passe d'application"
```

Dans Visual Studio : clic droit sur le projet > Gérer les secrets utilisateur. **Ne mettez jamais ce mot de passe dans `appsettings.json`** : le dépôt est public.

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
  wwwroot/       Interface : css/site.css (commun), css/pages/ (par page), js/, img/, fonts/
tests/GestionRestaurant.Tests/   Tests xUnit (base en mémoire : TestDb.Creer())
```

### Interface

- Couleurs, espacements, polices et composants communs (boutons, cartes, tableaux, formulaires) : `wwwroot/css/site.css`. Réutilisez-les dans vos nouvelles pages.
- Éléments partagés dans `Views/Shared/` : `_Statut` (badge), `_EtatVide` (liste vide), `_Messages`, `_ModaleConfirmation`.
- La photo d'un plat est choisie d'après son nom dans `Views/Shared/Affichage.cs`. Un plat non reconnu affiche un dessin.
- Crédits et licences : `wwwroot/img/accueil/CREDITS.md` et `wwwroot/fonts/LISEZMOI.md`.

### Ajouter vos tables

1. Créer vos classes dans `Models/` et ajouter vos `DbSet` dans `Data/RestaurantContext.cs` (dans votre section).
2. Créer la migration : `Add-Migration NomDeVotrePartie` dans Visual Studio, ou en ligne de commande :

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
