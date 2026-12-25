# Isabel Castadere — Portfolio photographique

Portfolio ASP.NET Core MVC .NET 9 pour Isabel Castadere. Direction artistique hybride : Dark Luxury pour l'accueil et les moments forts, Minimalist Editorial pour les galeries et les pages de contenu.

## Stack
- .NET 9 / ASP.NET Core MVC (compatible Visual Studio 2022 17.12+)
- PostgreSQL, Entity Framework Core 9, Npgsql
- Docker / Docker Compose
- GitHub Actions

## Structure
- `src/IsabelCastadere.Web` : application MVC
- `src/IsabelCastadere.Application` : contrats applicatifs
- `src/IsabelCastadere.Domain` : entités métier
- `src/IsabelCastadere.Infrastructure` : persistance PostgreSQL

## Démarrage local
Prérequis : Visual Studio 2022 17.14.42 avec la charge de travail ASP.NET et le SDK .NET 9, et Docker.
1. Copier `.env.example` vers `.env` et définir un mot de passe robuste.
2. Démarrer PostgreSQL : `docker compose up -d db`.
3. Définir `ConnectionStrings__DefaultConnection` vers PostgreSQL local.
4. Ouvrir `IsabelCastadere.sln` dans Visual Studio 2022, puis compiler en Release.

## Migrations EF Core
Les migrations sont une étape de livraison explicite ; elles ne sont pas exécutées automatiquement au démarrage.
```powershell
dotnet tool install --global dotnet-ef --version 9.0.23
dotnet ef migrations add InitialCreate --project src/IsabelCastadere.Infrastructure --startup-project src/IsabelCastadere.Web --output-dir Persistence/Migrations
dotnet ef database update --project src/IsabelCastadere.Infrastructure --startup-project src/IsabelCastadere.Web
```

## Docker
Créer `.env` depuis `.env.example`, puis : `docker compose up --build -d`. L'application écoute sur le port 8080 et expose `/health`.

## blitz.cloud
Connecter ce dépôt à blitz.cloud, choisir le Dockerfile racine, configurer le port HTTP 8080, provisionner PostgreSQL et définir `DATABASE_URL` ou `ConnectionStrings__DefaultConnection` comme variable secrète. Configurer le health check sur `/health`. Le code adapte le port à la variable `PORT` lorsqu'elle est fournie.

## Note de support
.NET 9 est requis ici pour la compatibilité avec Visual Studio 2022 17.14.42. Cette version est arrivée en fin de support Microsoft le 10 novembre 2026 ; prévoir une montée vers .NET 10 dès qu'un environnement Visual Studio 2026 sera disponible.

## Avant mise en production
- Remplacer les images de démonstration par les photographies dont Isabel détient les droits.
- Confirmer biographie, adresse e-mail et réseaux sociaux.
- Générer et appliquer la migration EF Core initiale.
- Ajouter authentification et autorisations avant de développer/publier le back-office.
- Configurer les sauvegardes PostgreSQL, domaine et HTTPS.

Ne jamais commiter de secrets, mots de passe ou chaînes de connexion de production.
