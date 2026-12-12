using HiddenIsland.Core.Monde;
namespace HiddenIsland.Core.Personnages;

public abstract class Heros : Personnage
{
    public int X { get; private set; }

    public int Y { get; private set; }

    public int ChanceEsquiver { get; protected set; }  // Quelles sont les chances d'esquiver une attaque.

    protected Heros(string nom, int pointsDeVieMax, int forceAttaque, int forceDefense)
        : base(nom, pointsDeVieMax, forceAttaque, forceDefense)
    {
    }

    public bool Placer(int x, int y, Carte carte)
    {
        if (carte.PeutMarcherSur(x, y))
        {
            X = x;
            Y = y;
            return true;
        }
        
        return false; 
    }
    
    public bool SeDeplacer(int dx, int dy, Carte carte)   // Colonne X et ligne Y, dx et dy sont les déplacements en X et Y, carte est la carte du jeu.
    {
        return Placer(X + dx, Y + dy, carte);  // On essaie de placer le héros à la nouvelle position (X + dx, Y + dy) sur la carte.
    }

    public override void RecevoirDegats(int degats)
    {
        if (Random.Shared.Next(100) < ChanceEsquiver)  // Si un nombre aléatoire entre 0 et 99 est inférieur à la chance d'esquiver, le héros esquive l'attaque.
        {
            return;  // Le héros esquive l'attaque, donc il ne subit pas de dégâts.
        }
        base.RecevoirDegats(degats);
    }

}

// un monstre = une clé : Bronze, argent, or.
// Choisir les trois différents types de héros.