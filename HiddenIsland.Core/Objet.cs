namespace HiddenIsland.Core;

public class Objet
{
    public string Nom {get; set; }
    public string Description {get; set; }
    public bool EstConsommable {get; set; }

    public Objet(string nom ,string description,bool etConsommable)
    {
        Nom = nom;
        Description = description;
        EstConsommable = EstConsommable;
    }
}
