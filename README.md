# Isabel Castadere — Portfolio photographique

Site portfolio ASP.NET Core MVC pour Isabel Castadere. Direction artistique hybride : Dark Luxury pour l'accueil et les moments forts, Minimalist Editorial pour les galeries et les pages de contenu.

## Stack
- .NET 10 / ASP.NET Core MVC
- PostgreSQL
- Entity Framework Core 10 + Npgsql
- Docker
- GitHub Actions

## Structure
- `src/IsabelCastadere.Web`: application ASP.NET Core MVC
- `src/IsabelCastadere.Application`: contrats applicatifs
- `src/IsabelCastadere.Domain`: entités métier
- `src/IsabelCastadere.Infrastructure`: persistance PostgreSQL
- `tests`: tests à ajouter dans les phases suivantes

## Démarrage local
Prérequis : .NET 10 SDK et Docker.

1. Copier `.env.example` vers `.env` et définir un mot de passe PostgreSQL robuste.
2. Démarrer PostgreSQL : `docker compose up -d db`.
3. Définir `ConnectionStrings__DefaultConnection` avec la chaîne locale.
4. Lancer : `dotnet run --project src/IsabelCastadere.Web`.

## Migrations EF Core
Les migrations doivent être générées et appliquées comme étape de livraison contrôlée, pas automatiquement au démarrage du site.

```bash
dotnet tool install --global dotnet-ef --version 10.*
dotnet ef migrations add InitialCreate --project src/IsabelCastadere.Infrastructure --startup-project src/IsabelCastadere.Web --output-dir Persistence/Migrations
dotnet ef database update --project src/IsabelCastadere.Infrastructure --startup-project src/IsabelCastadere.Web
```

## Docker
Créer `.env` depuis `.env.example`, puis exécuter `docker compose up --build -d`. L'application écoute sur le port 8080 et expose `/health`.

## Déploiement blitz.cloud
1. Connecter ce dépôt GitHub à blitz.cloud.
2. Configurer un déploiement Dockerfile depuis la racine.
3. Définir le port HTTP interne à 8080.
4. Provisionner PostgreSQL et définir le secret `ConnectionStrings__DefaultConnection`.
5. Configurer le health check sur `/health`.
6. Déployer et vérifier les logs et la page d'accueil.

Les noms exacts des options dans l'interface blitz.cloud sont à confirmer lors de la configuration du service.

## Avant publication
- Remplacer les photographies de démonstration par les œuvres autorisées d'Isabel.
- Confirmer l'adresse e-mail, les liens sociaux et les textes biographiques.
- Générer et appliquer la migration initiale.
- Ajouter l'authentification et l'autorisation avant de publier le back-office.
- Configurer les sauvegardes PostgreSQL, le domaine et HTTPS.

Ne jamais commiter de secrets, mots de passe, clés API ou chaînes de connexion de production.
