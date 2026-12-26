# Isabel Castadere — Portfolio photographique

Portfolio ASP.NET Core MVC .NET 9 pour Isabel Castadere. Direction artistique hybride : Dark Luxury pour l'accueil et les moments forts, Minimalist Editorial pour les galeries et les pages de contenu.

## Stack
- .NET 9 / ASP.NET Core MVC (Visual Studio 2022 17.14.42)
- PostgreSQL 17, Entity Framework Core 9, Npgsql
- ASP.NET Core Identity : authentification, rôles Administrateur et Éditeur
- Docker / Docker Compose
- GitHub Actions

## Structure
- `src/IsabelCastadere.Web` : application MVC, pages publiques et espace d’administration
- `src/IsabelCastadere.Application` : contrats applicatifs
- `src/IsabelCastadere.Domain` : entités métier et CMS
- `src/IsabelCastadere.Infrastructure` : PostgreSQL, Identity, migration et initialisation
- `scripts` : scripts PowerShell pour PostgreSQL local de test

## Démarrage local avec Visual Studio 2022

Prérequis : Visual Studio 2022 17.14.42 avec la charge de travail ASP.NET, le SDK .NET 9 et Docker Desktop.

### 1. Créer et démarrer PostgreSQL de test

À la racine du dépôt, dans PowerShell :

```powershell
.\scripts\Start-Postgres-Test.ps1
```

Le script crée PostgreSQL 17, la base `isabelcastadere_test`, l'utilisateur local `isabel`, publie le port `5433` uniquement sur `127.0.0.1` et génère `src/IsabelCastadere.Web/appsettings.Development.json` (fichier ignoré par Git).

### 2. Définir le premier compte administrateur

Le premier compte est créé automatiquement au démarrage si les deux variables d'environnement suivantes sont définies :

```powershell
$env:ADMIN_EMAIL = "admin@votre-domaine.fr"
$env:ADMIN_PASSWORD = "Choisir-Un-Mot-De-Passe-Tres-Solide-2026!"
```

Mot de passe requis : 12 caractères minimum, avec majuscule, minuscule, chiffre et caractère spécial. Ces valeurs ne doivent jamais être écrites dans le dépôt, dans `appsettings.json` ou dans un fichier versionné.

Pour que Visual Studio hérite de ces variables, démarrez Visual Studio depuis cette même fenêtre PowerShell ou définissez-les dans les variables d'environnement Windows puis redémarrez Visual Studio.

### 3. Lancer l'application

Ouvre `IsabelCastadere.sln`, définis `IsabelCastadere.Web` comme projet de démarrage et lance avec F5.

Au démarrage, l'application applique les migrations EF Core disponibles et initialise les contenus par défaut (profil, blocs de texte, collections, menu et paramètres). Les contenus déjà existants ne sont pas écrasés.

Vérifie le endpoint `/health` à l'adresse indiquée par Visual Studio.

### 4. Ouvrir le back-office

Accède à :

```text
https://localhost:7123/Admin/Account/Login
```

Utilise l'adresse et le mot de passe définis à l'étape 2. Le menu Administration est également proposé dans le site public lorsque l'utilisateur est connecté.

### Mot de passe administrateur oublié

À la racine du dépôt, lance :

```powershell
.scriptsReset-Admin-Password.ps1
```

Le script demande le nouveau mot de passe de façon masquée, confirme sa saisie, se connecte à la base PostgreSQL locale et réinitialise le compte correspondant à l'adresse e-mail affichée par défaut. Il crée ce compte administrateur s'il n'existe pas encore. Le serveur Web n'est pas laissé démarré par le script.

Si l'adresse est différente, passe-la en paramètre :

```powershell
.scriptsReset-Admin-Password.ps1 -AdminEmail "votre-adresse@example.fr"
```

Démarre d'abord PostgreSQL avec `.scriptsStart-Postgres-Test.ps1` si nécessaire. **Ne pas utiliser l'option `-Reset`** : elle efface les données de la base locale.

## Fonctions du back-office

L'espace `/Admin` permet de gérer :
- **Pages du site** : édition des cinq pages existantes (Accueil, Galeries, L’artiste, Nouvelles / Événements et Contact). Chaque page regroupe ses sections de texte et ses emplacements d’image. Il n’est pas possible de créer une page depuis l’administration.
- **Nouvelles / Événements** : création, modification, brouillon, publication et suppression d’articles ou d’annonces, avec résumé, texte, dates, lieu, image issue de la médiathèque et liens facultatifs vers un site web, Facebook et Instagram. Les publications visibles sont accessibles sur `/Actualites` et disposent chacune d’une page de détail.
- **Images des pages** : sélection d’une image déjà importée dans la médiathèque ; aucun chemin de fichier à saisir dans l’éditeur de pages.
- **Collections** : catégories du portfolio, descriptions, couvertures, ordre et publication.
- **Photographies** : ajout multiple et gestion des photos directement dans leur collection.
- **Médiathèque** : téléversement JPG, PNG et WebP (15 Mo maximum), aperçu, réutilisation et suppression des images non utilisées.
- **Profil artiste** : nom, signature, biographie, portrait, contact et réseaux sociaux.
- **Messages de contact** : les demandes du formulaire public sont validées puis enregistrées dans PostgreSQL ; elles sont consultables, marquables comme lues/non lues et supprimables dans l’administration. Aucun e-mail automatique n’est envoyé tant qu’un service SMTP n’est pas configuré.
- **Menus du site** : libellés, URL, visibilité, ordre et ouverture dans un nouvel onglet.
- **Paramètres** : titre, signature et description SEO, ainsi que des paramètres personnalisés.
- **Utilisateurs & rôles** : création de comptes Administrateur/Éditeur et activation/désactivation des comptes (réservé aux Administrateurs).

Les rôles sont les suivants :
- **Administrateur** : accès à toutes les fonctions, y compris les comptes utilisateurs.
- **Éditeur** : gestion des contenus, galeries, médias, profil, messages, navigation et paramètres ; pas de gestion des comptes.

Les images téléversées depuis le back-office sont stockées dans `wwwroot/uploads` et sont accessibles publiquement par leur chemin `/uploads/...`. Sur blitz.cloud, le volume correspondant est `/app/wwwroot/uploads`. Pour une application déjà créée, vérifier qu'il apparaît dans Settings → Files and backups ; s'il faut l'ajouter manuellement, le dossier est vide au départ et les fichiers existants ne sont pas recopiés. Sur l'offre gratuite, les volumes fichiers ne sont pas sauvegardés automatiquement ; PostgreSQL est sauvegardé chaque nuit. Les photos originales haute résolution et les archives privées doivent rester hors de `wwwroot`.

## Migrations EF Core

La migration initiale du CMS est présente dans le dépôt et appliquée automatiquement au démarrage. Pour créer ensuite une nouvelle migration après une évolution du modèle :

```powershell
$env:ASPNETCORE_ENVIRONMENT = "Development"
dotnet tool install --global dotnet-ef --version 9.0.23
dotnet ef migrations add NomDeLaMigration --project src/IsabelCastadere.Infrastructure --startup-project src/IsabelCastadere.Web --output-dir Persistence/Migrations
```

La connexion de conception est lue depuis `appsettings.Development.json` ou `ConnectionStrings__DefaultConnection`.

## Docker Compose

1. Copier `.env.example` vers `.env`.
2. Définir `POSTGRES_PASSWORD`, `ADMIN_EMAIL` et `ADMIN_PASSWORD` dans le fichier local `.env`.
3. Exécuter `docker compose up --build -d`.

Dans Docker Compose, l'application contacte PostgreSQL par le nom de service `db`. Le script PowerShell de test utilise un conteneur séparé et le port local 5433.

## Publication GitHub vers blitz.cloud

Le dépôt est prêt pour un déploiement Docker .NET 9 sur blitz.cloud. Le Dockerfile est à la racine du dépôt, expose HTTP 8080 et utilise l'image Linux standard x86-64 attendue par la plateforme.

### 1. Connecter le dépôt GitHub

1. Dans blitz.cloud, ouvrir **Put an app online** puis choisir **Git**.
2. Connecter le compte GitHub (ne pas simplement coller l'URL publique si tu veux les déploiements automatiques).
3. Autoriser l'accès au dépôt `castadere200260/WebIsabelCastadere`.
4. Sélectionner la branche `main`, puis choisir le Dockerfile à la racine.
5. Mettre l'application en ligne et vérifier dans Settings que **Deploy every push** est activé.

Avec le compte GitHub connecté, les nouveaux commits poussés sur `main` déclenchent un nouveau déploiement. Sur l'offre gratuite, blitz.cloud peut construire l'image avec GitHub Actions ; cela nécessite l'autorisation de créer et lancer des workflows. Sinon, le build peut être exécuté par les serveurs de blitz.cloud.

### 2. Définir les paramètres privés

Dans l'onglet **Environment** de l'application, renseigner :
- `ConnectionStrings__DefaultConnection` : URI PostgreSQL complète si tu souhaites imposer explicitement la base existante ;
- `ADMIN_EMAIL` : adresse du compte administrateur initial ;
- `ADMIN_PASSWORD` : mot de passe administrateur.

Les variables sont stockées de manière chiffrée par blitz.cloud et appliquées au prochain redémarrage. Ne jamais commiter le mot de passe de la base ni celui de l'administrateur.

Si la base PostgreSQL est reliée directement à l'application dans blitz.cloud, la plateforme injecte `DATABASE_URL`. Le code l'utilise automatiquement lorsque `ConnectionStrings__DefaultConnection` est absente. La valeur explicite `ConnectionStrings__DefaultConnection` est prioritaire lorsqu'elle est définie.

### 3. Vérifier le port et le stockage des images

- Port de l'application : `8080`. La plateforme fournit `PORT` et le programme l'écoute sur `0.0.0.0`.
- HTTPS : géré automatiquement par blitz.cloud ; ASP.NET Core traite le schéma HTTPS transmis par le proxy.
- Dossier des images téléversées : `/app/wwwroot/uploads`.

Le Dockerfile déclare ce dossier avec `VOLUME`. Dans **Settings → Files and backups**, vérifier que `/app/wwwroot/uploads` figure dans les dossiers persistants. Pour une application déjà créée, l'ajouter manuellement s'il manque. Un dossier ajouté est vide au départ : les anciens fichiers du conteneur ne sont pas copiés automatiquement.

Les bases PostgreSQL sont sauvegardées chaque nuit. Sur l'offre gratuite, les volumes de fichiers ne bénéficient pas de sauvegardes nocturnes : télécharger régulièrement une copie des photographies téléversées.

L'application accepte les deux formats suivants :
- une URI PostgreSQL (`postgresql://utilisateur:mot-de-passe@hôte:5432/base`) dans `ConnectionStrings:DefaultConnection` ;
- une chaîne Npgsql classique (`Host=...;Port=5432;Database=...;Username=...;Password=...`).

Pour la configuration de production, utiliser l'une des deux possibilités :
- **Base Blitz reliée à l'application** : Blitz injecte automatiquement `DATABASE_URL`. L'application utilise cette valeur uniquement si `ConnectionStrings__DefaultConnection` n'est pas renseignée.
- **Connexion explicite à une base existante** : renseigner `ConnectionStrings__DefaultConnection` dans l'onglet Environment de l'application. Cette valeur est prioritaire sur `DATABASE_URL`.

Les deux formats sont acceptés : URI PostgreSQL (`postgresql://...`) et chaîne Npgsql (`Host=...;Database=...;Username=...;Password=...`). Le mode SSL est `Prefer` : la connexion fonctionne sur le réseau privé Blitz sans TLS et négocie TLS si le chiffrement est activé pour la base.

Exemple de structure (remplacer les valeurs par celles fournies par Blitz, sans publier le mot de passe) :

```text
ConnectionStrings__DefaultConnection=postgresql://<utilisateur>:<mot-de-passe>@<hôte>:5432/<base>
```

Ne pas placer le mot de passe de production dans `appsettings.json`, dans un commit Git ou dans une image Docker publiée. Le dépôt étant public, toute chaîne de connexion contenant un vrai mot de passe serait visible par tous. Le fichier local `appsettings.Production.json` est ignoré par Git.

Définir également `ADMIN_EMAIL` et `ADMIN_PASSWORD` dans les paramètres privés Blitz. Ces deux variables sont des secrets de déploiement. Le Dockerfile expose le port 8080, lit la variable `PORT` et déclare `/app/wwwroot/uploads` comme volume persistant pour les images téléversées depuis le back-office.

## Avant mise en production
- Remplacer les images de démonstration par les photographies dont Isabel détient les droits.
- Confirmer la biographie, l'adresse e-mail et les réseaux sociaux.
- Vérifier le compte administrateur initial et créer un second compte administrateur de secours.
- Vérifier le volume média `/app/wwwroot/uploads`, sauvegarder séparément les fichiers téléversés sur l'offre gratuite, et configurer le domaine. HTTPS est fourni automatiquement par blitz.cloud.
- Prévoir un stockage objet/CDN si la bibliothèque photo devient volumineuse.

.NET 9 est conservé pour rester compatible avec Visual Studio 2022 17.14.42. Prévoir une montée de version lorsque l'environnement de développement le permettra.

Ne jamais commiter de mots de passe, fichiers de configuration locaux ou chaînes de connexion de production.