# Partie 4 — Gestion des commandes (`feature/commandes`)

Documentation de l'implémentation de la **Partie 4 (Commandes)** du projet **Gestion du restaurant**.

## Objectifs couverts

- **Passer une commande** : par un `Client` (pour son propre compte) ou par un `Serveur` / `Gerant` (pour un client sélectionné, avec association du `ServeurId` si prise par un serveur).
- **Choix du mode de commande (`ModeCommande`)** :
  - `SUR_PLACE` (*Sur place*) : sélection obligatoire d'une `TableRestaurant` active (`EstActive == true`).
  - `A_EMPORTER` (*À emporter*) : aucune table associée (`TableRestaurantId` forcé à `null`).
- **Personnalisation** : remarque libre (`Personnalisation`, max 250 caractères) sur chaque ligne de commande.
- **Calcul du total et suivi du statut** :
  - Calcul côté serveur des prix unitaires (à partir de `Plat.Prix`), des sous-totaux (`Quantite * PrixUnitaire`) et du `Total` de la commande.
  - Suivi et évolution du statut via `StatutCommande` : `EnAttente` → `Validee` → `EnPreparation` → `Prete` → `Servie`, ou `Annulee`.

---

## Fichiers ajoutés et modifiés

### 1. Modèles (`src/GestionRestaurant/Models/`)
- `ModeCommande.cs` : énumération `SUR_PLACE`, `A_EMPORTER`.
- `StatutCommande.cs` : énumération `EnAttente`, `Validee`, `EnPreparation`, `Prete`, `Servie`, `Annulee`.
- `Commande.cs` : `IdCommande`, `DateCommande`, `Statut`, `Total`, `ModeCommande`, `ClientId`/`Client`, `ServeurId`/`Serveur`, `TableRestaurantId`/`TableRestaurant`, `Lignes`.
- `LigneCommande.cs` : `IdLigneCommande`, `Quantite`, `PrixUnitaire`, `SousTotal`, `Personnalisation`, `CommandeId`/`Commande`, `PlatId`/`Plat`.
- `Serveur.cs` : ajout de la propriété de navigation `List<Commande> Commandes`.
- `Plat.cs` : modèle minimal conforme au diagramme de classes (`IdPlat`, `Nom`, `Description`, `Prix`, `Disponibilite`) pour permettre la compilation et l'exécution en attendant le merge de la Partie 3 (*Menu*).

### 2. Base de données & Migrations (`src/GestionRestaurant/Data/` et `Migrations/`)
- `RestaurantContext.cs` :
  - Ajout des `DbSet<Plat> Plats`, `DbSet<Commande> Commandes`, `DbSet<LigneCommande> LignesCommande`.
  - Conversion des enums `Statut` et `ModeCommande` en `string`.
  - Configuration des relations (`Commande` → `Client`, `Serveur`, `TableRestaurant` en `DeleteBehavior.Restrict` ; `LigneCommande` → `Commande` en `DeleteBehavior.Cascade` ; `LigneCommande` → `Plat` en `DeleteBehavior.Restrict`).
- `Migrations/20261216132333_AjouterCommandes.cs` (et `.Designer.cs` / `RestaurantContextModelSnapshot.cs`) : création des tables `Plats`, `Commandes` et `LignesCommande`.
- `DbInitializer.cs` : initialisation de 7 plats de démonstration si la table `Plats` est vide.

### 3. Logique métier, ViewModels & Contrôleur
- `ViewModels/CommandeViewModel.cs` : `CommandeFormViewModel` et `LigneCommandeFormViewModel`.
- `Services/CommandeService.cs` (enregistré en scoped dans `Program.cs`) :
  - `CreerCommandeAsync` : validation du client, du serveur, du mode/table, de la disponibilité des plats, et calcul des sous-totaux et du total.
  - `ModifierCommandeAsync` : mise à jour d'une commande non clôturée (`!= Servie` et `!= Annulee`) et recalcul du total.
  - `ChangerStatutAsync` / `EstTransitionValide` / `StatutSuivant` : contrôle des transitions de statut autorisées.
  - `AnnulerParClientAsync` : permet au client propriétaire d'annuler une commande tant qu'elle est `EnAttente`.
- `Controllers/CommandesController.cs` :
  - `Index(statut, mode)` (`[Authorize(Roles = "Serveur,Gerant")]`) : liste des commandes avec filtres par statut et mode.
  - `MesCommandes()` (`[Authorize(Roles = "Client")]`) : historique des commandes du client connecté.
  - `Details(id)` : accès pour `Serveur`/`Gerant`, et uniquement au propriétaire pour `Client` (`Forbid()` sinon).
  - `Create` (GET/POST) : passage de commande pour `Client`, `Serveur` ou `Gerant`.
  - `Edit` (GET/POST), `ChangerStatut` (POST), `Delete` / `DeleteConfirmed` (`[Authorize(Roles = "Serveur,Gerant")]`).
  - `Annuler` (POST, `[Authorize(Roles = "Client")]`).

### 4. Interface Web (`src/GestionRestaurant/Views/` & `wwwroot/js/`)
- `Views/Commandes/_Formulaire.cshtml` : formulaire partagé avec sélection du mode, choix de table, sélection client (pour staff), tableau dynamique des plats et champ de personnalisation.
- `Views/Commandes/Create.cshtml` & `Edit.cshtml` : création et modification de commande.
- `wwwroot/js/commandes-form.js` : affichage/masquage du champ table selon le mode, ajout/suppression dynamique de lignes avec réindexation, et calcul en temps réel des sous-totaux et du total estimé.
- `Views/Commandes/Index.cshtml` : vue staff avec filtres, badges de statut et passage rapide au statut suivant.
- `Views/Commandes/MesCommandes.cshtml` : vue client avec suivi et annulation possible si `EnAttente`.
- `Views/Commandes/Details.cshtml` & `Delete.cshtml` : récapitulatif détaillé et confirmation de suppression.
- `Views/Shared/_Layout.cshtml`, `Controllers/HomeController.cs` et `Views/Home/Index.cshtml` : liens de navigation et aperçu des commandes sur la page d'accueil selon le rôle.

### 5. Tests (`tests/GestionRestaurant.Tests/`)
- `CommandeServiceTests.cs` (9 tests) : création sur place et à emporter, refus sans table / table inactive / plat indisponible / sans lignes, personnalisation, modification + recalcul du total, transitions de statut, annulation client.
- `CommandesControllerTests.cs` (5 tests) : création côté `Client` et côté `Serveur`, restriction `Details` entre clients (`ForbidResult`), filtrage `Index`, suppression `DeleteConfirmed`.
- Résultat de la suite `dotnet test` (avec `DOTNET_ROLL_FORWARD=Major`) : **24 tests réussis sur 24** (`0` échec).

---

## Notes d'intégration avec les autres parties

- **Partie 3 (Menu et stock)** : la classe `Plat` devra être fusionnée avec celle de la Personne 3 (ajout des relations vers `Composition`, etc.), puis brancher la décrémentation du stock lorsque la commande passe au statut `Validee`.
- **Partie 5 (Ventes)** : `Vente` pourra référencer `Commande` (`IdCommande`) selon le diagramme de classes.
