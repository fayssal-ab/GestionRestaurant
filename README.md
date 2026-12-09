# Gestion d'un Restaurant

Projet .NET.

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

- [ ] Inscription et connexion
- [ ] Droits selon le rôle (Client, Serveur, Gérant)
- [ ] Gestion des informations des employés
- [ ] Gestion des rôles
- [ ] Base de données · Backend · Interface · Tests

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
