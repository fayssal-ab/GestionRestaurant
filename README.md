# Gestion d'un Restaurant

Projet .NET.

**Objectif :** assurer une gestion efficace pour offrir une expérience culinaire de qualité tout en maintenant la rentabilité du restaurant.

## Équipe

Fayssal Abaibat · Walid Anadif · Aymane Rabi · Ismail El Idrissi · Ilyass El Harrak

| Module | Classes | Responsable |
|---|---|---|
| 1. Authentification et employés | Utilisateur, Client, Employe, Serveur, Gerant, Role | à définir |
| 2. Réservations et tables | Reservation, TableRestaurant | à définir |
| 3. Menu et stock | Plat, Ingredient, Composition | à définir |
| 4. Commandes | Commande, LigneCommande, ModeCommande | à définir |
| 5. Ventes et planning | Vente, Facture, Horaire, Tache | à définir |

Chacun fait sa partie : **base de données, backend, interface et tests**.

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

## Détail par module

1. **Authentification et employés** — inscription et connexion, droits selon le rôle, gestion des employés et des rôles.
2. **Réservations et tables** — gestion des tables, réserver / annuler, vérifier disponibilité et capacité, espace client.
3. **Menu et stock** — gestion du menu et des ingrédients, alerte seuil minimum, diminuer le stock quand une commande est validée.
4. **Commandes** — passer une commande, sur place / à emporter, personnalisation, total et statut.
5. **Ventes et planning** — enregistrer les ventes, facture et remise, consulter les ventes, horaires et tâches.

## Diagrammes

- [Diagramme de classes](docs/diagramme-classes.jpg)
- [Diagramme de cas d'utilisation](docs/diagramme-cas-utilisation.jpg)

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
