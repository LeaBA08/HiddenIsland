# Hidden Island

Jeu de rôle au tour par tour développé en C# avec Blazor WebAssembly, dans le cadre du cours de programmation orientée objet.

## Concept

Hidden Island est un jeu de rôle au tour par tour. Trois îles flottantes, reliées
par des ponts, abritent trois peuples. Le joueur choisit un personnage et commence
sur l'île de son peuple. Pour atteindre la quatrième île, l'île secrète, il doit
obtenir une clé sur chaque île, puis vaincre le boss final.

**Victoire** : atteindre l'île secrète. **Défaite** : les points de vie du héros
tombent à zéro.

## Règles et mécaniques

- **Exploration** : déplacement case par case sur une carte en grille ; certaines
  cases sont infranchissables (arbres, bâtiments).
- **Îles** : chaque île oblige le joueur à battre le monstre de l'île avant de passer
  à la suivante. Le joueur obtient une clé par île achevée. Les îles sont reliées par
  des ponts, gardés par les monstres.
- **Combat** : une rencontre ouvre un écran de combat au tour par tour (Attaquer, Fuir, Objet).
  Les dégâts valent la force d'attaque moins la force de défense de la cible, avec un minimum de 1.
- **Monstres** : chaque monstre a un niveau qui détermine ses statistiques.
  Le niveau dépend de l'ordre de visite des îles.
- **Peuples** : trois peuples, avec des statistiques de départ différentes
  (magiciens, sirènes, fées).
- **Quêtes** : combattre des monstres, récupérer des objets pour se battre, etc.

## Documentation technique

### Structure de la solution

| Projet | Rôle |
|---|---|
| `HiddenIsland.Core` | Toute la logique du jeu (personnages, monde, objets, combat). Aucun code d'affichage. |
| `HiddenIsland.Web` | Interface en Blazor WebAssembly. Elle affiche l'état du jeu et transmet les actions du joueur. |
| `HiddenIsland.Console` | Projet de tests de la logique, sans interface. |

Dans `Core`, les classes sont rangées par thème : `Monde`, `Personnages`, `Objets`, `Combats`.

### Diagramme de classes

```mermaid
classDiagram
    class Personnage {
        <<abstract>>
        +string Nom
        +int PointsDeVie
        +int PointsDeVieMax
        +int ForceAttaque
        +int ForceDefense
        +bool EstVivant
        +Attaquer(Personnage cible) int
        +RecevoirDegats(int degats)
        +Soigner(int points)
    }
    class Heros {
        <<abstract>>
        +int X
        +int Y
        +int ChanceEsquiver
        +Placer(int x, int y, Carte carte) bool
        +SeDeplacer(int dx, int dy, Carte carte) bool
        +RecevoirDegats(int degats)
    }
    class Magicien
    class Sirene
    class Fee {
        +Soigner(int points)
    }
    class Monstre {
        <<abstract>>
    }
    class MonstreA
    class MonstreB
    class MonstreC

    class TypeCase {
        <<enumeration>>
        Herbe
        Fontaine
        Arbre
        Batiment
    }
    class Case {
        +TypeCase Terrain
        +Monstre Monstre
        +bool ContientMonstre
        +EstFranchissable() bool
        +MettreUnMonstre(Monstre monstre)
        +EnleverMonstre()
    }
    class Carte {
        -Grille
        +int Largeur
        +int Hauteur
        +EstDansLaLimite(int x, int y) bool
        +ObtenirCase(int x, int y) Case
        +PeutMarcherSur(int x, int y) bool
    }
    class Ile {
        +string Nom
        +Carte CarteIle
    }

    class Combat {
        -notes
        +Heros Joueur
        +Monstre Adversaire
        +IReadOnlyList~string~ Journal
        +bool EstTermine
        +bool HerosGagne
        +JouerTour()
    }

    class IUtilisable {
        <<interface>>
        +Utiliser()
    }
    class Objet {
        +string Nom
        +string Description
        +bool EstConsommable
    }
    class ObjetConsommable {
        +string Effet
        +Utiliser()
    }
    class ObjetPermanent
    class CatalogueObjets {
        <<static>>
    }

    Personnage <|-- Heros
    Personnage <|-- Monstre
    Heros <|-- Magicien
    Heros <|-- Sirene
    Heros <|-- Fee
    Monstre <|-- MonstreA
    Monstre <|-- MonstreB
    Monstre <|-- MonstreC

    Objet <|-- ObjetConsommable
    Objet <|-- ObjetPermanent
    IUtilisable <|.. ObjetConsommable
    CatalogueObjets ..> ObjetConsommable
    CatalogueObjets ..> ObjetPermanent

    Ile "1" *-- "1" Carte
    Carte "1" *-- "many" Case
    Case --> TypeCase
    Case "1" o-- "0..1" Monstre
    Combat --> Heros
    Combat --> Monstre
    Heros ..> Carte : se déplace sur
```

## Instructions pour exécuter le projet

### Prérequis

- [.NET SDK 10](https://dotnet.microsoft.com/download)
- Git
- Visual Studio récent, ou VS Code avec l'extension C# Dev Kit (le fichier de solution est au
  format `.slnx`)

### Lancer le jeu

```bash
git clone https://github.com/LeaBA08/HiddenIsland.git
cd HiddenIsland
dotnet run --project HiddenIsland.Web
```

Le terminal affiche une adresse locale (du type `http://localhost:5xxx`). Ouvre-la dans un
navigateur, puis va sur la page `/jeu` (lien **Jeu** dans le menu de gauche).

Pour que l'application se recharge à chaque modification du code :

```bash
dotnet watch --project HiddenIsland.Web
```

### Lancer les tests en console

```bash
dotnet run --project HiddenIsland.Console
```

## Équipe

Projet réalisé par trois étudiantes de deuxième année de bachelier en informatique.