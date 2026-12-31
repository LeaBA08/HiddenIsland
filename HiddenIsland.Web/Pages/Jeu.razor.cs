using HiddenIsland.Core.Monde;
using HiddenIsland.Core.Personnages;
using HiddenIsland.Core.Combats;
using HiddenIsland.Core.Objets;

namespace HiddenIsland.Web.Pages;

public partial class Jeu
{
    private Carte carte = CreerCarte();
    private static Carte CreerCarte()
    {
        Case[,] tableau = new Case[8,8];

        for (int i = 0; i < tableau.GetLength(0); i++) 
        { 
            for (int j = 0; j < tableau.GetLength(1); j++) 
            { 
                tableau[i,j] = new Case(TypeCase.Herbe);
            } 
        }
        tableau[1,1] = new Case(TypeCase.Arbre);
        tableau[1,7] = new Case(TypeCase.Arbre);
        tableau[4,1] = new Case(TypeCase.Arbre);
        tableau[5,4].MettreUnMonstre(new MonstreA());
        tableau[3,3].MettreUnObjet(CatalogueObjets.Potion);
        tableau[2,1].MettreUnObjet(CatalogueObjets.Epee);
        Carte carte = new Carte(tableau);
        return carte;
    }

    private static string CouleurDe(TypeCase type ) => type switch{
        TypeCase.Herbe => "vertClair",
        TypeCase.Fontaine => "bleu",
        TypeCase.Arbre => "vertFonce",
        TypeCase.Batiment => "gris",
        _ => "noir"
    };

    private static string EmojiDe(Personnage personne) => personne switch
    {
        Magicien => "🧙",
        Fee => "🧚",
        Sirene => "🧜",
        Monstre => "🧌",
        _ => "❓"
    };
    private static string EmojiObjet(Objet objet) => objet switch
    {
        ObjetConsommable => "🧪",
        ObjetPermanent => "⚔️",
        _ => "❓"
    };
    private string? message;
    int dernierDx;
    int dernierDy;
    private string nomJoueur = "";


    private Heros? hero;

    Combat? combat;

    private Case? ObtenirCase()
    {
        if (hero == null)
        {
            return null;
        }
        Case? caseHero = carte.ObtenirCase(hero.X, hero.Y);
        return caseHero;
    }

    private void Bouger(int dx, int dy)
    {
        if (hero == null)
        {
            return;
        }
        message = null;
        combat = null;
        bool aBouge = hero.SeDeplacer(dx, dy, carte);
        if (aBouge)
        {
            dernierDx = dx;
            dernierDy = dy;
            Case? caseHero = ObtenirCase();
            if (caseHero != null && caseHero.Monstre != null)
            {
                combat = new Combat(hero, caseHero.Monstre);
            } else if (caseHero != null && caseHero.Objet != null)
            {
                string nomObjet = caseHero.Objet.Nom;
                if (hero.RamasserDepuisCase(caseHero))
                {
                    message = "Vous ramassez " + nomObjet;
                }
            }
        }
    }

    public void ChoisirHero(Heros hero)
    {
        this.hero = hero;
    }

    public void Fuir()
    {
        if (hero == null)
        {
            return;
        }
        hero.SeDeplacer(-dernierDx, -dernierDy, carte);
        combat = null;
        message = "Vous prenez la fuite...";
    }

    public void ActionAttaquer()
    {
        if (combat == null)
        {
            return;
        }
        combat.JouerTour();
        if (combat.HerosGagne)
        {
            Case? caseHero = ObtenirCase();
            if (caseHero != null)
            {
                caseHero.EnleverMonstre();  
            }
        }

    }

    public void Continuer()
    {
        combat = null;
    }

    public void Recommencer()
    {
        message = null;
        carte = CreerCarte();
        hero = null;
        combat = null;

    }
}