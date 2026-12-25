# Isabel Castadere — Portfolio photographique

Portfolio ASP.NET Core MVC .NET 10 pour Isabel Castadere. Direction artistique hybride : Dark Luxury pour l'accueil et les moments forts, Minimalist Editorial pour les galeries et les pages de contenu.

## Stack
- .NET 10 / ASP.NET Core MVC
- PostgreSQL, Entity Framework Core 10, Npgsql
- Docker / Docker Compose
- GitHub Actions

## Structure
- `src/IsabelCastadere.Web` : application MVC
- `src/IsabelCastadere.Application` : contrats applicatifs
- `src/IsabelCastadere.Domain` : entités métier
- `src/IsabelCastadere.Infrastructure` : persistance PostgreSQL

## Démarrage local
Prérequis : .NET 10 SDK et Docker.
1. Copier `.env.example` vers `.env` et définir un mot de passe robuste.
2. Démarrer PostgreSQL : `docker compose up -d db`.
3. Définir `ConnectionStrings__DefaultConnection` vers PostgreSQL local.
4. Lancer : `dotnet run --project src/IsabelCastadere.Web`.

## Migrations EF Core
Les migrations sont une étape de livraison explicite ; elles ne sont pas exécutées automatiquement au démarrage.
```bash
dotnet tool install --global dotnet-ef --version 10.*
dotnet ef migrations add InitialCreate --project src/IsabelCastadere.Infrastructure --startup-project src/IsabelCastadere.Web --output-dir Persistence/Migrations
dotnet ef database update --project src/IsabelCastadere.Infrastructure --startup-project src/IsabelCastadere.Web
```

## Docker
Créer `.env` depuis `.env.example`, puis : `docker compose up --build -d`. L'application écoute sur le port 8080 et expose `/health`.

## blitz.cloud
Connecter ce dépôt à blitz.cloud, choisir le Dockerfile racine, configurer le port HTTP 8080, provisionner PostgreSQL et définir `DATABASE_URL` ou `ConnectionStrings__DefaultConnection` comme variable secrète. Configurer le health check sur `/health`. Le code adapte le port à la variable `PORT` lorsqu'elle est fournie.

## Avant mise en production
- Remplacer les images de démonstration par les photographies dont Isabel détient les droits.
- Confirmer biographie, adresse e-mail et réseaux sociaux.
- Générer et appliquer la migration EF Core initiale.
- Ajouter authentification et autorisations avant de développer/publier le back-office.
- Configurer les sauvegardes PostgreSQL, domaine et HTTPS.

Ne jamais commiter de secrets, mots de passe ou chaînes de connexion de production.
