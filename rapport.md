# Tower Defense 2k26 — Rapport d'Architecture et de Conception

## 1. Introduction et mise en contexte

Ce projet est un jeu de **Tower Defense** développé en **C# (.NET 10.0)** avec le framework graphique **Avalonia UI (12.1.4)** et **CommunityToolkit.Mvvm (8.4.2)**, suivant l'architecture **MVVM (Model-View-ViewModel)**.

Le joueur doit défendre son **Nexus** (500 PV) contre des vagues successives d'ennemis (`Mob`), définies dans `config/waves.json`. Les ennemis suivent un chemin sur une carte (`Map`), chargée depuis `config/map.json`. Pour cela, il dispose d'un budget initial en or lui permettant de construire, d'améliorer et de vendre différentes tours (`Tower`) aux comportements variés (dégâts simples, dégâts de zone *AOE*, ralentissement). La logique métier est entièrement isolée dans `Tower_Defense/Models/` et testée unitairement dans le projet `ModelTests/`.

| Tour | Prix | Dégâts | Comportement |
|---|---|---|---|
| `BaseTower` | 30 or | 25 | touche un seul ennemi |
| `AoeTower` | 100 or | 20 | touche aussi les ennemis à une case de l'impact |
| `SlowingTower` | 75 or | 15 | divise par deux la vitesse de l'ennemi pendant une seconde |

| Ennemi | PV | Vitesse (cases par seconde) | Or gagné | Dégâts au Nexus |
|---|---|---|---|---|
| `BaseMob` | 200 | 1 | 25 | 25 |
| `FastMob` | 70 | 1,5 | 25 | 5 |
| `ToughMob` | 800 | 0,75 | 300 | 50 |

La partie est gagnée quand toutes les vagues sont éliminées, et perdue quand le Nexus est détruit. Le score correspond aux dégâts infligés aux ennemis.

---

## 2. Fonctionnalité supplémentaire choisie : le sort du joueur

En plus de ses tours, le joueur dispose d'un **sort**, l'**Éclair** : un bouton de l'écran de jeu inflige 50 dégâts à **tous les ennemis présents sur la carte**. Le sort doit ensuite se recharger pendant 20 secondes. Le joueur doit donc choisir le bon moment : l'utiliser tôt sur quelques ennemis, ou attendre qu'une vague soit complète.

- **Modèle** : la classe abstraite `Spell` gère ce qui est commun à tous les sorts (lancement, temps de recharge). `LightningSpell` définit seulement son nom, son temps de recharge et son effet sur un ennemi.
- **Règles** : `World.CastSpell()` refuse le sort s'il se recharge ou s'il n'y a aucun ennemi, pour ne jamais le gaspiller. Les dégâts comptent dans le score, et un ennemi tué par le sort rapporte son or.
- **Boucle de jeu** : le temps de recharge avance dans `World.Update`. Il s'arrête donc quand la partie est en pause.
- **Interface** : `GameViewModel` affiche le nom du sort ou les secondes restantes, et désactive le bouton quand le sort ne peut pas être lancé.
- **Tests** : `LightningSpellTest` et `CastSpellTest` vérifient l'effet, la recharge, le score et l'or, sans Avalonia.

### Persistance des scores

Le projet enregistre aussi le score de chaque partie, et le menu affiche les meilleurs :

- **Modèle de données** : `ScoreEntry` et `GameResult` (`Won` / `Lost` / `Stopped`) représentent le résultat d'une partie terminée.
- **Abstraction et stockage** : L'interface `IScoreStore` définit le contrat de lecture (`Load()`) et d'écriture (`Add(ScoreEntry)`). L'implémentation `JsonScoreStore` sérialise les scores au format JSON dans `scores.json` (à la racine de la solution), avec gestion des cas limites (fichier absent ou JSON corrompu).
- **Intégration MVVM** : `MainViewModel` reçoit un `IScoreStore` par injection de dépendances. À la fin d'une partie (`ShowGameOver`), le score est enregistré via `_scores.Add(entry)`, puis rechargé au retour sur le menu principal (`MenuViewModel`) pour afficher le dernier score et les cinq meilleurs.

---

## 3. Diagramme de classes

Le diagramme est séparé en trois parties pour rester lisible : le jeu dans son ensemble, les entités, puis les design patterns.

### 3.1 Vue d'ensemble

```mermaid
classDiagram
    class World {
        +int Budget
        +int Score
        +int NexusHp
        +bool IsWon
        +bool IsLost
        +Build(TowerFactory factory, int x, int y) bool
        +Upgrade(Tower tower) bool
        +Sell(Tower tower) void
        +CastSpell() bool
        +StartWaves(WaveConfig waves) void
        +Update(int elapsedMs) void
    }
    class IScoreStore {
        <<interface>>
        +Load() IReadOnlyList~ScoreEntry~
        +Add(ScoreEntry entry) void
    }

    class Map {
        +int Width
        +int Height
        +IReadOnlyList~Position~ Path
        +Position Spawn
        +Position NexusPosition
        +IsPath(int x, int y) bool
    }
    class WaveConfig {
        +int DelayBetweenWavesMs
        +List~Wave~ Waves
    }
    class Catalog {
        <<static>>
        +Towers
        +Mobs
        +Strategies
    }

    World o-- Map
    World --> WaveConfig
    World ..> Catalog
    MapLoader ..> Map : lit map.json
    WaveLoader ..> WaveConfig : lit waves.json
    World o-- Entity : ennemis et projectiles
    World o-- Structure : tours
    World *-- Nexus
    World --> Spell
    IScoreStore <|.. JsonScoreStore
    MainViewModel --> IScoreStore

    ViewModelBase <|-- MainViewModel
    ViewModelBase <|-- MenuViewModel
    ViewModelBase <|-- GameViewModel
    ViewModelBase <|-- GameOverViewModel
    ViewModelBase <|-- TowerPanelViewModel
    MainViewModel ..> MenuViewModel : crée
    MainViewModel ..> GameViewModel : crée
    MainViewModel ..> GameOverViewModel : crée
    GameViewModel *-- World
    GameViewModel ..> TowerPanelViewModel : crée
    GameViewModel ..> Catalog : tours de la boutique
    TowerPanelViewModel ..> Catalog : stratégies
```

### 3.2 Entités et effets

```mermaid
classDiagram
    class Entity {
        <<abstract>>
        +Position Position
        +IsAlive() bool
    }
    class Structure {
        +Position Position
    }
    class Mob {
        <<abstract>>
        +string Color
        +int HpBar
        +int MaxHp
        +TakeDamage(int damage) void
        +GoldValue() int
        +Attack() int
        +double Speed
        +double CurrentSpeed
        +AddEffect(Effect effect) void
    }
    class Effect {
        <<abstract>>
        +int RemainingMs
        +double SpeedFactor
        +Update(Mob mob, int elapsedMs) void
        #Act(Mob mob, int elapsedMs) void
    }
    class Projectile {
        <<abstract>>
        +Vector Direction
        +double SplashRadius
        +Hit(Mob target) void
    }
    class Tower {
        <<abstract>>
        +string Color
        +int Level
        +int Range
        +int FireDelayMs
        +TargetStategy Strategy
        +Upgrade() void
        +Shoot() Projectile
    }
    class Nexus {
        +int HpBar
        +IsReachedBy(Position pos) bool
    }

    Entity <|-- Mob
    Entity <|-- Projectile
    Entity <|-- Nexus
    Structure <|-- Tower

    Mob <|-- BaseMob
    BaseMob <|-- FastMob
    BaseMob <|-- ToughMob

    Projectile <|-- BaseProjectile
    BaseProjectile <|-- AoeProjectile
    BaseProjectile <|-- SlowingProjectile

    Tower <|-- BaseTower
    BaseTower <|-- AoeTower
    BaseTower <|-- SlowingTower

    Effect <|-- SlowEffect
    Mob o-- Effect
    SlowingProjectile ..> SlowEffect : crée

    class IDamageable {
        <<interface>>
        +TakeDamage(int damage) void
    }
    class IMovable {
        <<interface>>
        +Move(Position position) void
    }
    class IValuable {
        <<interface>>
        +GoldValue() int
    }
    IDamageable <|.. Mob
    IDamageable <|.. Nexus
    IMovable <|.. Mob
    IMovable <|.. Projectile
    IValuable <|.. Mob
    IValuable <|.. Tower
```

### 3.3 Design patterns

```mermaid
classDiagram
    class TowerFactory {
        <<abstract>>
        +string Name
        +int Price
        +Create(Position pos) Tower
    }
    TowerFactory <|-- BaseTowerFactory
    TowerFactory <|-- AoeTowerFactory
    TowerFactory <|-- SlowingTowerFactory

    class IBuyable {
        <<interface>>
        +string Name
        +int Price
    }
    IBuyable <|.. TowerFactory

    class MobFactory {
        <<abstract>>
        +Position Position
        +Spawn() Mob
    }
    MobFactory <|-- BaseMobFactory
    MobFactory <|-- FastMobFactory
    MobFactory <|-- ToughMobFactory

    class ProjectileFactory {
        <<abstract>>
        +Create(Position start, Position target, int damage) Projectile
    }
    ProjectileFactory <|-- BaseProjectileFactory
    ProjectileFactory <|-- AoeProjectileFactory
    ProjectileFactory <|-- SlowingProjectileFactory

    class TargetStategy {
        <<abstract>>
        #Position _from
        +string Name
        +Targeting(List~Entity~ ents) List~Mob?~
    }
    TargetStategy <|-- CloserFirst
    TargetStategy <|-- WeakerFirst

    class Spell {
        <<abstract>>
        +string Name
        +int CooldownMs
        +bool IsReady
        +Cast(IEnumerable~Mob~ mobs) bool
        +Recharge(int elapsedMs) void
        #Affect(Mob mob) void
    }
    Spell <|-- LightningSpell

    TowerFactory ..> Tower : crée
    MobFactory ..> Mob : crée
    ProjectileFactory ..> Projectile : crée
    BaseTower --> ProjectileFactory : utilise
    Tower --> TargetStategy : utilise
```

---

## 4. Diagramme de séquences (Construction d'une tour et fin de partie)

```mermaid
sequenceDiagram
    actor Joueur
    participant GameVM as GameViewModel
    participant World as World
    participant Factory as TowerFactory
    participant MainVM as MainViewModel
    participant Store as IScoreStore

    Joueur->>GameVM: Clique sur une case (x, y) avec une tour sélectionnée
    GameVM->>World: Build(factory, x, y)
    World->>World: Vérifie Map.IsInside, !IsPath, !HasTowerAt, Budget >= Price
    World->>Factory: Create(pos)
    Factory-->>World: Nouvelle instance de Tower
    World->>World: Budget -= factory.Price & _structs.Add(tower)
    World-->>GameVM: true

    loop Toutes les 16 ms
        GameVM->>World: Update(16)
        GameVM->>World: Lit IsWon et IsLost
    end

    Note over Joueur,Store: En fin de partie (Victoire ou Défaite)
    GameVM->>MainVM: ShowGameOver(ScoreEntry)
    MainVM->>Store: Add(entry)
    Store-->>MainVM: Sauvegarde dans scores.json
    MainVM->>MainVM: Affiche GameOverViewModel
```

---

## 5. Diagramme d'activité (un tick de la boucle de jeu)

Le `DispatcherTimer` de `GameViewModel` appelle `World.Update` toutes les 16 ms. Le modèle met à jour son état, puis l'interface l'affiche et vérifie si la partie est finie.

```mermaid
flowchart TD
    A([Tick du timer : début de World.Update]) --> B[Recharger le sort du joueur]
    B --> C{Un ennemi doit apparaître ?}
    C -- Oui --> D[Créer l'ennemi avec sa MobFactory]
    D --> C
    C -- Non --> E[Avancer les ennemis selon leur vitesse et leurs effets]
    E --> F[Mettre à jour les effets des ennemis]
    F --> G{Une tour est prête et a une cible à portée ?}
    G -- Oui --> H[Créer un projectile et relancer le délai de tir]
    H --> G
    G -- Non --> I[Déplacer les projectiles]
    I --> J{Un projectile touche un ennemi ?}
    J -- Oui --> K[Appliquer ses dégâts et son effet]
    K --> J
    J -- Non --> L[Ajouter les dégâts infligés au score]
    L --> M{Un ennemi est arrivé sur la base ?}
    M -- Oui --> N[La base perd des PV et l'ennemi disparaît]
    N --> M
    M -- Non --> O[Retirer les ennemis morts et gagner leur or]
    O --> P([Fin de World.Update])
    P --> Q[GameViewModel met à jour l'affichage]
    Q --> R{World.IsWon ou World.IsLost ?}
    R -- Non --> S([Attendre le tick suivant])
    R -- Oui --> T[Arrêter le timer et enregistrer le score]
    T --> U([Afficher la page de fin])
```

---

## 6. Design Patterns utilisés

### 6.1. Factory Method (`TowerFactory`, `MobFactory`, `ProjectileFactory`)
- **Problème résolu** : `World` doit pouvoir construire différents types de tours (`BaseTower`, `AoeTower`, `SlowingTower`) et faire apparaître différents types d'ennemis (`BaseMob`, `FastMob`, `ToughMob`) sans être couplé à leurs constructeurs concrets ni contenir de longs blocs `switch` / `if-else`.
- **Justification** : `World.Build(TowerFactory factory, int x, int y)` délègue entièrement l'instanciation à `factory.Create(pos)` et récupère le prix via `factory.Price`. De même, les vagues retrouvent la `MobFactory` d'un ennemi grâce à son nom dans `waves.json`. Les fabriques disponibles sont regroupées dans une seule classe, `Catalog`.

### 6.2. Strategy (`TargetStategy`, `CloserFirst`, `WeakerFirst`)
- **Problème résolu** : Une tour doit pouvoir changer de politique de ciblage (viser l'ennemi le plus proche ou le plus faible) sans dupliquer la logique de tir ni modifier les classes `Tower` ou `World`.
- **Justification** : L'algorithme de sélection de cible est encapsulé dans la classe abstraite `TargetStategy` (`Targeting(List<Entity> ents)`). `CloserFirst` et `WeakerFirst` fournissent des implémentations interchangeables à l'exécution. Chaque tour possède sa propre stratégie (`Tower.Strategy`), que le joueur change pendant la partie depuis le panneau de la tour. Les stratégies proposées viennent de `Catalog.Strategies`.

### 6.3. Template Method (`Spell`, `Effect`)
- **Problème résolu** : Tous les sorts se lancent et se rechargent de la même façon ; seul leur effet change. Sans ce pattern, chaque sort devrait réécrire la gestion du temps de recharge.
- **Justification** : `Spell.Cast` fixe les étapes (vérifier que le sort est prêt, appliquer l'effet à chaque ennemi, lancer la recharge) et délègue l'effet à la méthode abstraite `Affect(Mob mob)`, que `LightningSpell` implémente. `Effect` suit la même idée : `Effect.Update` applique l'effet puis diminue le temps restant, et chaque effet définit seulement ce qu'il change (`SpeedFactor` ou `Act`).

---

## 7. Principes SOLID appliqués

### 7.1. Open/Closed Principle (OCP)
Le jeu est **ouvert à l'extension mais fermé à la modification**. `World` manipule uniquement des abstractions et ne teste jamais le type concret d'une tour, d'un ennemi ou d'un projectile :
- une tour est créée par sa `TowerFactory`, et définit ses dégâts, sa portée et son délai de tir ;
- un ennemi définit ses points de vie, sa vitesse (`Speed`), son or et ses dégâts ;
- un projectile applique lui-même son effet (`Hit`), et l'effet décide de ce qu'il change sur l'ennemi.

Une nouvelle tour, un nouvel ennemi ou une nouvelle stratégie demande donc de nouvelles classes et **une seule ligne** d'inscription dans `Catalog`. Un nouvel effet n'a besoin d'aucune inscription : c'est le projectile qui le crée.

### 7.2. Dependency Inversion Principle (DIP)
`MainViewModel` ne dépend pas de l'implémentation concrète `JsonScoreStore`, mais de l'interface `IScoreStore` injectée via son constructeur `MainViewModel(IScoreStore scores)`. Cela permet de remplacer facilement le mécanisme de stockage (base de données, mémoire pour les tests unitaires dans `MenuScoresTest`) sans toucher au ViewModel.

### 7.3. Interface Segregation Principle (ISP)
Les capacités des entités sont découpées en petites interfaces spécialisées dans `Models/Entities/` (`IDamageable`, `IMovable`, `IBuyable`, `IValuable`) plutôt qu'une interface unique imposant des méthodes inutiles aux classes qui n'en ont pas besoin :
- `Mob` se déplace, subit des dégâts et rapporte de l'or : il implémente `IMovable`, `IDamageable` et `IValuable` ;
- `Nexus` subit des dégâts mais ne bouge pas : il implémente seulement `IDamageable` ;
- `Projectile` se déplace mais ne peut pas être blessé : il implémente seulement `IMovable` ;
- `Tower` a une valeur de revente : elle implémente seulement `IValuable` ;
- la boutique affiche des `IBuyable` : elle a besoin du nom et du prix, pas de savoir comment la tour est construite.

---

## 8. Démonstration de l'extensibilité

Les exemples `CannonTower`, `BossMob` et `PoisonEffect` ci-dessous sont vérifiés par `ExtensionTest` : ces classes n'existent que dans les tests, et le jeu les accepte sans aucun changement.

### Ajouter un nouveau type de tour (ex. `CannonTower`)
1. Créer la tour et sa fabrique dans `Models/Towers/`. Ici, elle tire lentement mais fait de gros dégâts :

```csharp
public class CannonTower : BaseTower
{
    public override string Color => "Gray";
    public override int FireDelayMs => 3000;

    public CannonTower(Position pos, int price) : base(pos, price)
    {
        Damage = 90;
    }
}

public class CannonTowerFactory : TowerFactory
{
    public override string Name => "Cannon";
    public override int Price => 120;
    public override Tower Create(Position pos) => new CannonTower(pos, Price);
}
```

2. Ajouter `new CannonTowerFactory()` dans `Catalog.Towers`. La tour apparaît dans la boutique ; ni `World`, ni l'interface ne changent.

### Ajouter un nouveau type d'ennemi (ex. `BossMob`)
1. Créer l'ennemi et sa fabrique dans `Models/Mobs/`. Ici, il est lent mais très résistant :

```csharp
public class BossMob(Position pos) : BaseMob(pos)
{
    public override string Color => "DarkRed";
    public override double Speed => 0.5;
    public override int HpBar { get; protected set => field = Math.Max(0, value); } = 2000;
    public override int GoldValue() => 500;
    public override int Attack() => 200;
}

public class BossMobFactory(Position pos) : MobFactory(pos)
{
    public override Mob Spawn() => new BossMob(Position);
}
```

2. Ajouter `["boss"] = spawn => new BossMobFactory(spawn)` dans `Catalog.Mobs`.
3. Utiliser `"boss"` comme `mobType` dans `config/waves.json`.

### Ajouter un nouvel effet (ex. `PoisonEffect`)
1. Créer l'effet dans `Models/Effects/`. Ici, l'ennemi perd 10 PV par seconde pendant 3 secondes :

```csharp
public class PoisonEffect() : Effect(3000)
{
    private int _elapsedMs;

    protected override void Act(Mob mob, int elapsedMs)
    {
        _elapsedMs += elapsedMs;
        if (_elapsedMs < 1000) return;

        _elapsedMs -= 1000;
        mob.TakeDamage(10); // every second
    }
}
```

2. Le donner à l'ennemi touché, dans la méthode `Hit` d'un nouveau projectile, comme le fait `SlowingProjectile` : `target.AddEffect(new PoisonEffect())`. `World` ne change pas, et les dégâts de l'effet comptent dans le score.

### Ajouter une nouvelle stratégie de ciblage (ex. `StrongerFirst`)
1. Créer la stratégie dans `Models/Towers/`. Ici, la tour vise l'ennemi qui a le plus de PV :

```csharp
public class StrongerFirst(Position pos) : TargetStategy(pos)
{
    public override string Name => "le plus résistant";

    public override List<Mob?> Targeting(List<Entity> ents) =>
        [ents.OfType<Mob>().MaxBy(mob => mob.HpBar)];
}
```

2. Ajouter `tower => new StrongerFirst(tower)` dans `Catalog.Strategies`. Elle apparaît dans le panneau de chaque tour.

### Ajouter une nouvelle carte
Il suffit de modifier `config/map.json`, sans toucher au code : la taille de la carte (`width`, `height`) et les coins du chemin (`corners`). `MapLoader` lit le fichier et `Map` relie les coins case par case. Le premier coin est le point d'apparition des ennemis, le dernier est le Nexus. Une carte incorrecte (coin hors de la carte, coins en diagonale, chemin absent) est refusée avec un message d'erreur.

### Ajouter un nouveau sort (ex. `PoisonSpell`)
1. Créer une classe dans `Models/Spells/` héritant de `Spell`, avec son `Name`, son `CooldownMs` et son effet dans `Affect(Mob mob)`.
2. Choisir ce sort à la création du monde, dans `GameViewModel` : `new World(100, map) { Spell = new PoisonSpell() }`. C'est la seule ligne à changer : `World`, le bouton et la recharge fonctionnent avec n'importe quel `Spell`.

---

## 9. Conclusion

L'architecture du projet **Tower Defense 2k26** repose sur une séparation claire des responsabilités grâce au pattern **MVVM**, une forte modularité assurée par les design patterns **Factory Method**, **Strategy** et **Template Method**, et le respect des principes **SOLID** (OCP, DIP, ISP). L'ajout de la persistance des scores via `IScoreStore` illustre concrètement cette maintenabilité : le stockage peut changer sans toucher au reste. Le regroupement des types dans `Catalog` complète cette approche, en offrant un socle solide et facilement extensible pour de futures fonctionnalités (nouvelles tours, nouveaux ennemis, nouveaux effets, nouvelles cartes). Le sort du joueur le montre bien : il a été ajouté sans modifier les tours, les ennemis ni les projectiles.
