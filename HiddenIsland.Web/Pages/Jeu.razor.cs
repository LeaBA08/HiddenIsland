using HiddenIsland.Core.Monde;
using HiddenIsland.Core.Personnages;

namespace HiddenIsland.Web.Pages;

public partial class Jeu
{
    // tout le contenu de l'ancien @code, sans l'accolade englobante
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


    private Sirene hero = new Sirene("Natsu");

    Monstre? monstreRencontre;
    private List<string> notes = new();

    private Case? ObtenirCase()
    {
        Case? caseHero = carte.ObtenirCase(hero.X, hero.Y);
        return caseHero;
    }

    private void Bouger(int dx, int dy)
    {
        monstreRencontre = null;
        bool aBouge = hero.SeDeplacer(dx, dy, carte);
        if (aBouge)
        {
            Case? caseHero = ObtenirCase();
            if (caseHero != null && caseHero.ContientMonstre)
            {
                monstreRencontre = caseHero.Monstre;
                notes.Clear();
            }
        }
    }

    public void ActionAttaquer()
    {
        if (monstreRencontre == null)
        {
            return;
        }
        int degats = hero.Attaquer(monstreRencontre);
        notes.Add($"{hero.Nom} fait {degats} de dégâts à {monstreRencontre.Nom}");
        if (monstreRencontre.EstVivant)
        {
            degats = monstreRencontre.Attaquer(hero);
            notes.Add($"{monstreRencontre.Nom} fait {degats} de dégâts à {hero.Nom}");
        } else
        {
            Case? caseHero = ObtenirCase();
            if (caseHero != null)
            {
                caseHero.EnleverMonstre();
                notes.Add("Victoire !!");   
            }
        }

    }

    public void Continuer()
    {
        monstreRencontre = null;
    }

    public void Recommencer()
    {
        carte = CreerCarte();
        hero = new Sirene("Natsu");
        monstreRencontre = null;
        notes.Clear();

    }
}