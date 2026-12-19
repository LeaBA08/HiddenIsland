using HiddenIsland.Core.Personnages;

namespace HiddenIsland.Core.Objets;

public class ObjetConsommable : Objet, IUtilisable
{
    public int PointsDeSoin { get; }

    public ObjetConsommable(string nom, string description, int pointsDeSoin)
        : base(nom, description)
    {
        PointsDeSoin = pointsDeSoin;
    }
    public string Utiliser(Personnage cible)
    {
        if (!cible.EstVivant)
            return $"{cible.Nom} est KO !";

        cible.Soigner(PointsDeSoin);

        return $"{cible.Nom} récupère {PointsDeSoin} points de vie.";
    }
}