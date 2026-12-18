using HiddenIsland.Core.Personnages;
namespace HiddenIsland.Core.Combats;

public class Combat // PUBLIC est important pour permettre a .Web et .Console d'accéder à la classe.
{
    private List<string> notes = new(); //creer les notes Note: Parce que private set interdit seulement de remplacer la liste, pas de modifier son contenu :
    public Heros Joueur {get;}
    public Monstre Adversaire {get;}
    public IReadOnlyList<string> Journal => notes; //lire les notes
    public Combat(Heros joueur, Monstre adversaire)
    {
        Joueur = joueur;
        Adversaire = adversaire;
    }
    public bool EstTermine => !(Joueur.EstVivant && Adversaire.EstVivant);
    public bool HerosGagne => Joueur.EstVivant && !Adversaire.EstVivant;


    //METHODES:

    public void JouerTour()
    {
        if (EstTermine)
        {
            return;
        }
        int degats = Joueur.Attaquer(Adversaire);
        notes.Add($"{Joueur.Nom} fait {degats} de dégâts à {Adversaire.Nom}");
        if (Adversaire.EstVivant)
        {
            degats = Adversaire.Attaquer(Joueur);
            notes.Add($"{Adversaire.Nom} fait {degats} de dégâts à {Joueur.Nom}");
            if (!Joueur.EstVivant)
            {  
                notes.Add("Game Over...");   
            }
        } else 
        {
           notes.Add("Victoire !!");   
        }
    }


}