# CSharpTraining

Projet d'entraînement pour apprendre et tester le C# et l'écosystème .NET : une petite API web ASP.NET Core de gestion de clients et de commandes, persistée avec Entity Framework Core sur SQLite, accompagnée de tests unitaires xUnit.

Ce n'est pas une application destinée à la production : le code sert de terrain d'expérimentation (minimal APIs, injection de dépendances, EF Core et ses migrations, tests avec un temps simulé...). Les commentaires du code font souvent le parallèle avec leurs équivalents Java / Spring.

## Stack technique

- .NET 11 / C#
- ASP.NET Core (minimal APIs) et Swagger (Swashbuckle)
- Entity Framework Core 11 avec SQLite
- xUnit et `Microsoft.Extensions.TimeProvider.Testing` pour les tests

## Structure du projet

```
csharp-training/
├── CSharpTraining.slnx              Solution regroupant les deux projets
├── CSharpTraining/                  API web
│   ├── Program.cs                   Configuration (DI, Swagger, EF Core) et endpoints
│   ├── Data/                        AppDbContext : accès à la base avec EF Core
│   ├── Models/                      Entités persistées (Client, Commande)
│   ├── Dtos/                        Objets d'entrée / sortie de l'API
│   ├── Services/                    Logique métier (ClientService, ExpirationService)
│   ├── Migrations/                  Migrations EF Core générant le schéma SQLite
│   ├── Properties/launchSettings.json   Profils de lancement (ports)
│   └── appsettings*.json            Configuration, dont la chaîne de connexion
└── CSharpTraining.Tests/            Tests unitaires xUnit
    └── Services/                    Mêmes dossiers que le projet testé
```

## Prérequis

- [SDK .NET 11](https://dotnet.microsoft.com/download)
- Facultatif, pour gérer les migrations : l'outil EF Core, dans la même version majeure qu'EF Core

  ```powershell
  dotnet tool install -g dotnet-ef --version 11.0.1
  ```

## Lancer en local

Depuis le dossier `csharp-training` :

```powershell
dotnet run --project CSharpTraining
```

L'API démarre sur http://localhost:5238 (profil `https` : https://localhost:7266).

Au démarrage, les migrations EF Core sont appliquées automatiquement : la base SQLite `store.db` est créée dans `CSharpTraining/` si elle n'existe pas. Ce fichier est local et n'est pas versionné.

En environnement `Development`, l'interface Swagger est disponible sur http://localhost:5238/swagger pour explorer et tester l'API.

### Endpoints

| Méthode | Route            | Description                                   |
|---------|------------------|-----------------------------------------------|
| GET     | `/clients/{id}`  | Retourne un client et son nombre de commandes |
| POST    | `/clients`       | Crée un client                                |

Exemple de création d'un client :

```powershell
Invoke-RestMethod -Method Post -Uri http://localhost:5238/clients -ContentType 'application/json' -Body '{"nom":"Tom"}'
```

## Lancer les tests

```powershell
dotnet test CSharpTraining.slnx
```

## Gérer la base de données

Après une modification des modèles ou de `AppDbContext`, créer une nouvelle migration depuis le dossier `CSharpTraining` :

```powershell
dotnet ef migrations add NomDeLaMigration
```

Elle sera appliquée au prochain démarrage de l'application, ou immédiatement avec :

```powershell
dotnet ef database update
```

Pour repartir d'une base vide, il suffit de supprimer `CSharpTraining/store.db` : elle sera recréée au prochain lancement.
