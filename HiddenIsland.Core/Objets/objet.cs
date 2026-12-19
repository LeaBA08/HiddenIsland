namespace HiddenIsland.Core.Objets;

public abstract class Objet
{
    public string Nom { get; }
    public string Description { get; }

    protected Objet(string nom, string description)
    {
        Nom = nom;
        Description = description;
    }
}