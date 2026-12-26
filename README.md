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

## Démarrage local avec Visual Studio 2022

Prérequis : Visual Studio 2022 17.14.42 avec la charge de travail ASP.NET et le SDK .NET 9, et Docker Desktop (ou une instance PostgreSQL locale).

### 1. Démarrer PostgreSQL avec Docker

À la racine du dépôt, dans PowerShell :

```powershell
Copy-Item .env.example .env
```

Ouvre ensuite `.env` et remplace la valeur de `POSTGRES_PASSWORD` par un mot de passe robuste.

Démarre la base :

```powershell
docker compose up -d db
```

Le port local `5432` est publié pour permettre à l'application lancée depuis Visual Studio de joindre le conteneur PostgreSQL.

### 2. Configurer la chaîne de connexion dans User Secrets

Dans Visual Studio :
1. Clic droit sur le projet `IsabelCastadere.Web`.
2. Sélectionner **Manage User Secrets**.
3. Ajouter le JSON ci-dessous en remplaçant le mot de passe par celui de `.env` :

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=isabelcastadere;Username=isabel;Password=VOTRE_MOT_DE_PASSE"
  }
}
```

Le projet possède un `UserSecretsId` dédié. Les User Secrets restent en dehors du dépôt Git et ne sont pas utilisés en production.

### 3. Lancer l'application

Ouvre `IsabelCastadere.sln`, définis `IsabelCastadere.Web` comme projet de démarrage, puis lance avec F5.

Vérifie le endpoint : `https://localhost:<port>/health`.

> Si PostgreSQL est déjà installé localement, tu peux utiliser son hôte, son port, son utilisateur et son mot de passe à la place des valeurs Docker ci-dessus.

## Migrations EF Core

Les migrations sont une étape de livraison explicite ; elles ne sont pas exécutées automatiquement au démarrage.

```powershell
dotnet tool install --global dotnet-ef --version 9.0.23
dotnet ef migrations add InitialCreate --project src/IsabelCastadere.Infrastructure --startup-project src/IsabelCastadere.Web --output-dir Persistence/Migrations
dotnet ef database update --project src/IsabelCastadere.Infrastructure --startup-project src/IsabelCastadere.Web
```

## Docker

Créer `.env` depuis `.env.example`, définir un mot de passe robuste puis exécuter :

```powershell
docker compose up --build -d
```

L'application écoute sur le port 8080 et expose `/health`. Le port PostgreSQL 5432 est aussi publié pour le développement local.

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

Ne jamais commiter de secrets, mots de passe ou chaînes de connexion de production.