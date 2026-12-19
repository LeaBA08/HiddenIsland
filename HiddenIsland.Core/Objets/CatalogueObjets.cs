namespace HiddenIsland.Core.Objets;

public static class CatalogueObjets
{
    // Objets consommables
    public static readonly ObjetConsommable Pansement =
        new("Pansement", "Soigne légèrement le héros", 10);

    public static readonly ObjetConsommable Potion =
        new("Potion", "Restaure les points de vie", 20);

    public static readonly ObjetConsommable Nourriture =
        new("Nourriture", "Permet de récupérer des points de vie", 15);

    // Objets permanents
    public static readonly ObjetPermanent Epee =
    new("Épée", "Une arme pour attaquer les monstres", 5);

    public static readonly ObjetPermanent Arc =
        new("Arc", "Une arme pour attaquer à distance", 3);
    
    public static readonly ObjetPermanent Bouclier =
        new("Bouclier", "Permet de se protéger des attaques", 0, 5);

    // Clés
    public static readonly ObjetPermanent CleBronze =
        new("Clé en bronze", "Permet de débloquer la deuxième île");

    public static readonly ObjetPermanent CleArgent =
        new("Clé en argent", "Permet de débloquer la troisième île");

    public static readonly ObjetPermanent CleOr =
        new("Clé en or", "Permet d'accéder à l'île secrète");
}