namespace HiddenIsland.Core.Personnages;

public abstract class Heros : Personnage
{
    protected Heros(string nom, int pointsDeVieMax, int forceAttaque, int forceDefense)
        : base(nom, pointsDeVieMax, forceAttaque, forceDefense)
    {
    }
}

// un monstre = un clé : Bronze, argent, or.
// Choisir les trois différents types de héros.