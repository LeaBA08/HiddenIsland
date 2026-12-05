using HiddenIsland.Core.Monde;
namespace HiddenIsland.Core.Personnages;

public abstract class Heros : Personnage
{
    public int X { get; private set; }

    public int Y { get; private set; }

    protected Heros(string nom, int pointsDeVieMax, int forceAttaque, int forceDefense)
        : base(nom, pointsDeVieMax, forceAttaque, forceDefense)
    {
    }

    public bool SeDeplacer(int dx, int dy, Carte carte)   // Colonne X et ligne Y, dx et dy sont les déplacements en X et Y, carte est la carte du jeu.
    {
        int nouvelleX = X + dx;
        int nouvelleY = Y + dy;

        Case? destination = carte.ObtenirCase(nouvelleX, nouvelleY);

        if (destination != null && destination.EstFranchissable())
        {
            X = nouvelleX;
            Y = nouvelleY;
            return true;
        }

        return false;
    }
}

// un monstre = un clé : Bronze, argent, or.
// Choisir les trois différents types de héros.