namespace HiddenIsland.Core.Objets;

public class CatalogueObjets
{
    public static ObjetConsommable Pansement = new ObjetConsommable(
        "Pansement",
        "Permet de récupérer des points de vie",
        "Soigne le joueur"
    );

    public static ObjetConsommable Potion = new ObjetConsommable(
        "Potion",
        "Permet de récupérer des points de vie",
          "Restaure les points de vie"
    );

    public static ObjetConsommable Nourriture = new ObjetConsommable(
        "Nourriture",
        "Permet de récupérer des points de vie",
        "Redonne de l'énergie"
    );

    public static ObjetPermanent Epee = new ObjetPermanent(
        "Épée",
        "Une arme pour attaquer les monstres"
    );

    public static ObjetPermanent Arc = new ObjetPermanent(
        "Arc",
        "Une arme pour attaquer à distance"
    );

    public static ObjetPermanent Bouclier = new ObjetPermanent(
        "Bouclier",
        "Permet de se protéger des attaques"
    );

    public static ObjetPermanent CleBronze = new ObjetPermanent(
        "Clé en bronze",
        "Permet de débloquer la deuxième île"
    );

    public static ObjetPermanent CleArgent = new ObjetPermanent(
        "Clé en argent",
        "Permet de débloquer la troisième île"
    );

    public static ObjetPermanent CleOr = new ObjetPermanent(
        "Clé en or",
        "Permet d'accéder à l'île secrète"
    );
}