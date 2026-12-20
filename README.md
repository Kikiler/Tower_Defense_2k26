# Tower Defense 2k26

Jeu de **Tower Defense** développé en **C# (.NET 10.0)** avec **Avalonia UI**.

> Pour l'analyse architecturale, les diagrammes UML, les design patterns et les principes SOLID, consultez [rapport.md](rapport.md).

---

## Comment jouer

- **Objectif** : Empêchez les vagues d'ennemis (`Mob`) d'atteindre votre **Nexus** (situé à la fin du chemin).
  - **Défaite** : Le Nexus est détruit (`IsLost`).
  - **Victoire** : Toutes les vagues configurées dans `Tower_Defense/config/waves.json` ont été vaincues et le Nexus est toujours en vie (`IsWon`).
- **Carte** : les ennemis apparaissent sur la case **orange** et suivent le chemin marron jusqu'à la case **bleue**, le Nexus. Les tours se construisent sur les cases vertes.
- **Ennemis** : le **violet** est l'ennemi de base, le **cyan** est rapide mais fragile, le **noir** est lent mais très résistant. Chacun inflige des dégâts différents au Nexus. Une barre au-dessus de chaque ennemi montre la vie qui lui reste : verte, puis orange, puis rouge.
- **Économie et tours** :
  - Vous démarrez avec un budget en or (`Budget`).
  - Sélectionnez un type de tour dans l'interface puis cliquez sur une case valide de la carte pour la construire (`World.Build`) : elle doit être **à l'intérieur de la carte**, **hors du chemin** des ennemis, **libre** (pas déjà occupée par une tour) et vous devez avoir assez d'or.
  - Trois types de tours sont disponibles :
    - **BaseTower** : tour standard à dégâts directs.
    - **AOETower** : tour infligeant des dégâts de zone (*Area of Effect*).
    - **SlowingTower** : tour ralentissant les ennemis touchés.
  - Cliquez sur une tour déjà posée pour ouvrir son panneau. Vous pouvez y :
    - l'**améliorer** (`World.Upgrade`) contre de l'or, jusqu'au niveau 3 : la pointe du triangle devient dorée au niveau 2, et sa base devient noire au niveau 3,
    - changer sa **cible** pendant la partie : l'ennemi le plus proche ou le plus faible,
    - la **vendre** (`World.Sell`) pour récupérer la moitié de l'or investi.
- **Sort du joueur** : le bouton **Éclair**, en bas à droite, inflige 50 dégâts à tous les ennemis présents sur la carte. Il se recharge ensuite pendant 20 secondes.
- **Menu** : le bouton **Menu** met la partie en pause et permet de la reprendre, de la recommencer ou de l'arrêter.
- **Scores** : À la fin de chaque partie (victoire, défaite ou partie arrêtée), votre score est automatiquement sauvegardé dans `scores.json` et consultable depuis le menu principal.

---

## Configurer le jeu

Ces deux fichiers se modifient sans toucher au code :

- `Tower_Defense/config/map.json` : la taille de la carte et les coins du chemin. Le premier coin est le point d'apparition, le dernier est le Nexus. Deux coins qui se suivent doivent être sur la même ligne ou la même colonne.
- `Tower_Defense/config/waves.json` : les vagues, avec le type, le nombre et l'intervalle des ennemis (`base`, `fast`, `tough`).

Relancez ensuite le jeu avec `dotnet run --project Tower_Defense`.

---

## Prérequis et dépendances

- **SDK requis** : [.NET 10.0 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) (voir `global.json`, version `10.0.0`).
- **Dépendances NuGet** (restaurées automatiquement lors du build) :
  - `Avalonia` (`12.1.4`), `Avalonia.Desktop` (`12.1.4`), `Avalonia.Themes.Fluent` (`12.1.4`), `Avalonia.Fonts.Inter` (`12.1.4`)
  - `CommunityToolkit.Mvvm` (`8.4.2`)

---

## Lancer le jeu en pratique

Depuis la racine du dépôt (`Tower_Defense/`) :

```bash
# 1. Restaurer les dépendances NuGet
dotnet restore

# 2. Compiler la solution
dotnet build

# 3. Lancer le jeu
dotnet run --project Tower_Defense
```

Pour exécuter les tests unitaires (`ModelTests`) :

```bash
dotnet test
```

---

## IDEs compatibles

Vous pouvez ouvrir la solution `Tower_Defense.sln` et lancer le projet avec :

- **JetBrains Rider** *(recommandé, la solution contient d'ailleurs une configuration `.DotSettings.user`)* : ouvrir `Tower_Defense.sln` puis cliquer sur **Run** sur le projet `Tower_Defense`.
- **Visual Studio** (Windows / Mac) : ouvrir `Tower_Defense.sln`, définir `Tower_Defense` comme projet de démarrage et appuyer sur **F5**.
- **Visual Studio Code** : ouvrir le dossier du projet avec l'extension **C# Dev Kit** installée, puis lancer via le panneau *Run and Debug* ou le terminal intégré (`dotnet run --project Tower_Defense`).
