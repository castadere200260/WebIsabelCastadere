# Isabel Castadere — Portfolio photographique

Portfolio ASP.NET Core MVC .NET 9 pour Isabel Castadere. Direction artistique hybride : Dark Luxury pour l'accueil et les moments forts, Minimalist Editorial pour les galeries et les pages de contenu.

## Stack
- .NET 9 / ASP.NET Core MVC (Visual Studio 2022 17.14.42)
- PostgreSQL 17, Entity Framework Core 9, Npgsql
- Docker / Docker Compose
- GitHub Actions

## Structure
- `src/IsabelCastadere.Web` : application MVC
- `src/IsabelCastadere.Application` : contrats applicatifs
- `src/IsabelCastadere.Domain` : entités métier
- `src/IsabelCastadere.Infrastructure` : persistance PostgreSQL
- `scripts` : scripts PowerShell pour PostgreSQL local de test

## Démarrage local avec Visual Studio 2022

Prérequis : Visual Studio 2022 17.14.42 avec la charge de travail ASP.NET, le SDK .NET 9 et Docker Desktop.

### 1. Créer et démarrer PostgreSQL de test

À la racine du dépôt, dans PowerShell :

```powershell
.\scripts\Start-Postgres-Test.ps1
```

Le script :
- crée un conteneur Docker PostgreSQL 17 nommé `isabelcastadere-postgres-test` ;
- crée la base `isabelcastadere_test` et l'utilisateur `isabel` ;
- publie le port `5433` uniquement sur `127.0.0.1` ;
- génère un mot de passe aléatoire local ;
- attend que PostgreSQL soit `healthy` ;
- génère `src/IsabelCastadere.Web/appsettings.Development.json` avec la chaîne de connexion locale.

Aucune configuration Visual Studio User Secrets n'est utilisée. Le fichier `appsettings.Development.json` est ignoré par Git et ne doit jamais être ajouté au dépôt.

Pour recréer entièrement la base (conteneur et données) :

```powershell
.\scripts\Start-Postgres-Test.ps1 -Reset
```

Pour arrêter le conteneur tout en conservant les données :

```powershell
.\scripts\Stop-Postgres-Test.ps1
```

Pour redémarrer, relance simplement `Start-Postgres-Test.ps1`.

### 2. Lancer l'application

Ouvre `IsabelCastadere.sln`, définis `IsabelCastadere.Web` comme projet de démarrage et sélectionne le profil `IsabelCastadere.Web` (Development), puis lance avec F5.

ASP.NET Core charge automatiquement `appsettings.Development.json` lorsque `ASPNETCORE_ENVIRONMENT=Development`, comme défini dans `Properties/launchSettings.json`.

Vérifie le endpoint `/health` à l'adresse indiquée par Visual Studio.

## Migrations EF Core

Les migrations sont une étape explicite ; elles ne sont pas exécutées automatiquement au démarrage.

Après avoir lancé PostgreSQL et créé `appsettings.Development.json`, ouvre un terminal PowerShell à la racine :

```powershell
$env:ASPNETCORE_ENVIRONMENT = "Development"
dotnet tool install --global dotnet-ef --version 9.0.23
dotnet ef migrations add InitialCreate --project src/IsabelCastadere.Infrastructure --startup-project src/IsabelCastadere.Web --output-dir Persistence/Migrations
dotnet ef database update --project src/IsabelCastadere.Infrastructure --startup-project src/IsabelCastadere.Web
```

## Docker Compose

Pour exécuter l'application et PostgreSQL ensemble :
1. Copier `.env.example` vers `.env`.
2. Définir `POSTGRES_PASSWORD` dans `.env`.
3. Exécuter `docker compose up --build -d`.

Dans Docker Compose, l'application contacte PostgreSQL par le nom de service `db`. Le script PowerShell de test utilise un conteneur séparé et le port local 5433.

## blitz.cloud

Connecter ce dépôt à blitz.cloud, choisir le Dockerfile racine, configurer le port HTTP 8080, provisionner PostgreSQL et définir `DATABASE_URL` ou `ConnectionStrings__DefaultConnection` comme variable secrète. Configurer le health check sur `/health`. Le code adapte le port à la variable `PORT` lorsqu'elle est fournie.

## Note de support

.NET 9 est utilisé pour rester compatible avec Visual Studio 2022 17.14.42. Cette version est arrivée en fin de support Microsoft le 10 novembre 2026 ; prévoir une montée vers .NET 10 lorsque l'environnement Visual Studio le permettra.

## Avant mise en production
- Remplacer les images de démonstration par les photographies dont Isabel détient les droits.
- Confirmer biographie, adresse e-mail et réseaux sociaux.
- Générer et appliquer la migration EF Core initiale.
- Ajouter authentification et autorisations avant de développer/publier le back-office.
- Configurer les sauvegardes PostgreSQL, domaine et HTTPS.

Ne jamais commiter de mots de passe, fichiers de configuration locaux ou chaînes de connexion de production.
