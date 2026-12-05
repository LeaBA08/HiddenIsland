namespace HiddenIsland.Core.Personnages;

public abstract class Monstre : Personnage
{
    protected Monstre(string nom, int pointsDeVieMax, int forceAttaque, int forceDefense)
        : base(nom, pointsDeVieMax, forceAttaque, forceDefense)
    {
    }
}

// Choisir les trois différents types de monstres.